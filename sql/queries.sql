-- Перевірка підключення
SELECT COUNT(*) AS tour_count FROM tours;

-- Тури з назвою готелю та країною
SELECT t.tour_id, t.tour_name, h.hotel_name, h.city, c.country_name,
       t.start_date, t.end_date, t.price_per_person, t.seats_total
FROM tours AS t
JOIN hotels AS h ON h.hotel_id = t.hotel_id
JOIN countries AS c ON c.country_id = h.country_id
ORDER BY t.start_date, t.tour_id;

-- Клієнти
SELECT client_id, full_name, email, phone
FROM clients
ORDER BY full_name;

-- Бронювання з клієнтами та турами
SELECT b.booking_id, c.full_name, t.tour_name, b.booked_at,
       b.people_count, b.booking_status
FROM bookings AS b
JOIN clients AS c ON c.client_id = b.client_id
JOIN tours AS t ON t.tour_id = b.tour_id
ORDER BY b.booked_at DESC, b.booking_id;

-- Оплати з даними пов'язаного бронювання
SELECT p.payment_id, c.full_name, t.tour_name, p.paid_at,
       p.amount, p.payment_method, p.payment_status
FROM payments AS p
JOIN bookings AS b ON b.booking_id = p.booking_id
JOIN clients AS c ON c.client_id = b.client_id
JOIN tours AS t ON t.tour_id = b.tour_id
ORDER BY p.paid_at DESC, p.payment_id;
