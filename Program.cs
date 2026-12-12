using Microsoft.Data.Sqlite;

namespace TourismAdoNet;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly string _databasePath = Path.Combine(AppContext.BaseDirectory, "tourism.db");
    private readonly Label _status = new();
    private readonly DataGridView _grid = new();
    private readonly Label _heading = new();

    public MainForm()
    {
        Text = "Туристична агенція — ADO.NET";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(950, 580);
        Size = new Size(1180, 720);
        Font = new Font("Segoe UI", 10F);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(18) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        var title = new Label { Text = "Туристична агенція", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 19F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        _status.Text = "Перевірка підключення…";
        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        header.Controls.Add(title, 0, 0);
        header.Controls.Add(_status, 0, 1);
        root.Controls.Add(header, 0, 0);

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 4, 0, 4) };
        AddViewButton(toolbar, "Тури", LoadTours);
        AddViewButton(toolbar, "Клієнти", LoadClients);
        AddViewButton(toolbar, "Бронювання", LoadBookings);
        AddViewButton(toolbar, "Оплати", LoadPayments);
        var reconnect = new Button { Text = "Перевірити підключення", AutoSize = true, Height = 38, Margin = new Padding(10, 0, 0, 0) };
        reconnect.Click += (_, _) => CheckConnection();
        toolbar.Controls.Add(reconnect);
        root.Controls.Add(toolbar, 0, 1);

        var dataArea = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        dataArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        dataArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _heading.Text = "Оберіть розділ";
        _heading.Dock = DockStyle.Fill;
        _heading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _heading.TextAlign = ContentAlignment.MiddleLeft;
        dataArea.Controls.Add(_heading, 0, 0);
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.RowHeadersVisible = false;
        _grid.BackgroundColor = Color.White;
        dataArea.Controls.Add(_grid, 0, 1);
        root.Controls.Add(dataArea, 0, 2);

        Shown += (_, _) => { CheckConnection(); LoadTours(); };
    }

    private static void AddViewButton(FlowLayoutPanel panel, string title, Action action)
    {
        var button = new Button { Text = title, AutoSize = true, Height = 38, Margin = new Padding(0, 0, 8, 0) };
        button.Click += (_, _) => action();
        panel.Controls.Add(button);
    }

    private SqliteConnection OpenConnection()
    {
        if (!File.Exists(_databasePath))
            throw new FileNotFoundException("Файл tourism.db не знайдено поруч із програмою.", _databasePath);
        var builder = new SqliteConnectionStringBuilder { DataSource = _databasePath, Mode = SqliteOpenMode.ReadOnly };
        var connection = new SqliteConnection(builder.ToString());
        connection.Open();
        return connection;
    }

    private void CheckConnection()
    {
        try
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM tours;";
            var count = Convert.ToInt32(command.ExecuteScalar());
            _status.Text = $"Підключення встановлено · SQLite · турів у базі: {count}";
            _status.ForeColor = Color.DarkGreen;
        }
        catch (Exception ex)
        {
            _status.Text = $"Помилка підключення: {ex.Message}";
            _status.ForeColor = Color.DarkRed;
        }
    }

    private void ShowQuery(string title, string sql)
    {
        try
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            using var reader = command.ExecuteReader();
            var table = new System.Data.DataTable();
            table.Load(reader);
            _heading.Text = $"{title} · записів: {table.Rows.Count}";
            _grid.DataSource = table;
        }
        catch (Exception ex)
        {
            _status.Text = $"Помилка запиту: {ex.Message}";
            _status.ForeColor = Color.DarkRed;
        }
    }

    private void LoadTours() => ShowQuery("Тури", """
        SELECT t.tour_id AS "ID туру", t.tour_name AS "Тур", h.hotel_name AS "Готель",
               h.city AS "Місто", c.country_name AS "Країна", t.start_date AS "Початок",
               t.end_date AS "Завершення", t.price_per_person AS "Ціна", t.seats_total AS "Місць"
        FROM tours AS t
        JOIN hotels AS h ON h.hotel_id = t.hotel_id
        JOIN countries AS c ON c.country_id = h.country_id
        ORDER BY t.start_date, t.tour_id;
        """);

    private void LoadClients() => ShowQuery("Клієнти", """
        SELECT client_id AS "ID клієнта", full_name AS "ПІБ", email AS "Email", phone AS "Телефон"
        FROM clients ORDER BY full_name;
        """);

    private void LoadBookings() => ShowQuery("Бронювання", """
        SELECT b.booking_id AS "ID бронювання", c.full_name AS "Клієнт", t.tour_name AS "Тур",
               b.booked_at AS "Дата", b.people_count AS "Мандрівників", b.booking_status AS "Статус"
        FROM bookings AS b
        JOIN clients AS c ON c.client_id = b.client_id
        JOIN tours AS t ON t.tour_id = b.tour_id
        ORDER BY b.booked_at DESC, b.booking_id;
        """);

    private void LoadPayments() => ShowQuery("Оплати", """
        SELECT p.payment_id AS "ID оплати", c.full_name AS "Клієнт", t.tour_name AS "Тур",
               p.paid_at AS "Дата", p.amount AS "Сума", p.payment_method AS "Спосіб", p.payment_status AS "Статус"
        FROM payments AS p
        JOIN bookings AS b ON b.booking_id = p.booking_id
        JOIN clients AS c ON c.client_id = b.client_id
        JOIN tours AS t ON t.tour_id = b.tour_id
        ORDER BY p.paid_at DESC, p.payment_id;
        """);
}
