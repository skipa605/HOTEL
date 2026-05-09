-- =====================================================
-- 1. Таблицы
-- =====================================================

-- Корпуса
CREATE TABLE IF NOT EXISTS buildings (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    class INT NOT NULL CHECK (class BETWEEN 1 AND 5),
    floor_count INT NOT NULL,
    rooms_per_floor INT NOT NULL,
    has_cleaning BOOLEAN DEFAULT TRUE,
    has_laundry BOOLEAN DEFAULT FALSE,
    has_dry_cleaning BOOLEAN DEFAULT FALSE,
    has_restaurant BOOLEAN DEFAULT FALSE,
    has_pool BOOLEAN DEFAULT FALSE,
    has_sauna BOOLEAN DEFAULT FALSE
);

-- Типы номеров
CREATE TABLE IF NOT EXISTS room_types (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    capacity INT NOT NULL,
    base_price_per_night DECIMAL(10,2) NOT NULL
);

-- Номера
CREATE TABLE IF NOT EXISTS rooms (
    id SERIAL PRIMARY KEY,
    room_type_id INT NOT NULL,
    building_id INT NOT NULL,
    room_number VARCHAR(10) NOT NULL,
    floor INT NOT NULL,
    is_free BOOLEAN DEFAULT TRUE,
    CONSTRAINT fk_rooms_room_type FOREIGN KEY (room_type_id) REFERENCES room_types(id) ON DELETE RESTRICT,
    CONSTRAINT fk_rooms_building FOREIGN KEY (building_id) REFERENCES buildings(id) ON DELETE CASCADE,
    UNIQUE(building_id, room_number)
);

-- Пользователи (клиенты, админы, бухгалтеры, сервисный персонал)
CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    phone VARCHAR(20),
    email VARCHAR(100),
    login VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    role VARCHAR(30) NOT NULL CHECK (role IN ('клиент', 'админ', 'бухгалтер', 'сервисный_персонал')) DEFAULT 'клиент',
    passport_number VARCHAR(50) UNIQUE,
    client_notes TEXT,
    work_schedule TEXT,
    can_manage_rooms BOOLEAN DEFAULT FALSE
);

-- Партнёры (организации, предоставляющие скидки)
CREATE TABLE IF NOT EXISTS partners (
    id SERIAL PRIMARY KEY,
    org_name VARCHAR(100) NOT NULL UNIQUE,
    notes TEXT,
    discount_percent INT DEFAULT 0 CHECK (discount_percent BETWEEN 0 AND 100),
    contract_number VARCHAR(50) UNIQUE,
    email VARCHAR(100),
    phone VARCHAR(20),
    org_type VARCHAR(50) NOT NULL,
    contact_person VARCHAR(100)
);

-- Бронирования
CREATE TABLE IF NOT EXISTS bookings (
    id SERIAL PRIMARY KEY,
    user_id INT NOT NULL,
    room_id INT NOT NULL,
    partner_id INT,
    extra_services_cost DECIMAL(10,2) DEFAULT 0.00,
    notes TEXT,
    accommodation_cost DECIMAL(10,2) NOT NULL,
    discount_amount DECIMAL(10,2) DEFAULT 0.00,
    total_paid DECIMAL(10,2) DEFAULT 0.00,
    status VARCHAR(20) NOT NULL CHECK (status IN ('забронировано', 'заселен', 'выселен', 'отменено')) DEFAULT 'забронировано',
    booking_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    check_in_date DATE NOT NULL,
    check_out_date DATE NOT NULL,
    CHECK (check_out_date > check_in_date),
    CONSTRAINT fk_bookings_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE RESTRICT,
    CONSTRAINT fk_bookings_room FOREIGN KEY (room_id) REFERENCES rooms(id) ON DELETE RESTRICT,
    CONSTRAINT fk_bookings_partner FOREIGN KEY (partner_id) REFERENCES partners(id) ON DELETE SET NULL
);

-- Услуги
CREATE TABLE IF NOT EXISTS services (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    type VARCHAR(50) CHECK (type IN ('питание', 'развлечения', 'бытовые', 'другое')),
    price DECIMAL(10,2) NOT NULL,
    description TEXT
);

-- Услуги бронирований (связующая таблица)
CREATE TABLE IF NOT EXISTS booking_services (
    id SERIAL PRIMARY KEY,
    booking_id INT NOT NULL,
    service_id INT NOT NULL,
    quantity INT DEFAULT 1,
    service_date DATE,
    CONSTRAINT fk_booking_services_booking FOREIGN KEY (booking_id) REFERENCES bookings(id) ON DELETE CASCADE,
    CONSTRAINT fk_booking_services_service FOREIGN KEY (service_id) REFERENCES services(id) ON DELETE RESTRICT
);

-- Неструктурированные данные (отзывы, жалобы, произвольные параметры)
CREATE TABLE IF NOT EXISTS unstructured_data (
    id SERIAL PRIMARY KEY,
    data_type VARCHAR(50) NOT NULL,
    related_entity VARCHAR(50) NOT NULL,
    entity_id INT NOT NULL,
    data JSONB NOT NULL DEFAULT '{}'::JSONB,
    metadata JSONB DEFAULT '{}'::JSONB,
    tags TEXT[],
    version INT DEFAULT 1,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INT,
    UNIQUE (data_type, related_entity, entity_id, version),
    CONSTRAINT fk_unstructured_user FOREIGN KEY (created_by_user_id) REFERENCES users(id) ON DELETE SET NULL
);

-- Логи (аудит)
CREATE TABLE IF NOT EXISTS logs (
    id SERIAL PRIMARY KEY,
    action VARCHAR(20) NOT NULL,
    table_name VARCHAR(30) NOT NULL,
    record_id INT,
    user_id INT,
    changes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_logs_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL
);

-- =====================================================
-- 2. Индексы для JSONB и массивов
-- =====================================================
CREATE INDEX IF NOT EXISTS idx_unstructured_type ON unstructured_data (data_type);
CREATE INDEX IF NOT EXISTS idx_unstructured_entity ON unstructured_data (related_entity, entity_id);
CREATE INDEX IF NOT EXISTS idx_unstructured_data ON unstructured_data USING GIN (data);
CREATE INDEX IF NOT EXISTS idx_unstructured_tags ON unstructured_data USING GIN (tags);
CREATE INDEX IF NOT EXISTS idx_unstructured_metadata ON unstructured_data USING GIN (metadata);

-- =====================================================
-- 3. Представления (Views)
-- =====================================================
-- Полная информация о бронированиях
CREATE OR REPLACE VIEW bookings_full_view AS
SELECT 
    b.id AS booking_id,
    b.booking_date,
    b.check_in_date,
    b.check_out_date,
    b.status,
    b.accommodation_cost,
    b.extra_services_cost,
    b.discount_amount,
    b.total_paid,
    b.notes,
    u.id AS user_id,
    u.first_name,
    u.last_name,
    u.phone,
    u.email,
    r.id AS room_id,
    r.room_number,
    r.floor,
    rt.name AS room_type_name,
    rt.capacity,
    rt.base_price_per_night,
    bld.id AS building_id,
    bld.name AS building_name,
    bld.class,
    p.id AS partner_id,
    p.org_name AS partner_name,
    p.discount_percent AS partner_discount
FROM bookings b
JOIN users u ON b.user_id = u.id
JOIN rooms r ON b.room_id = r.id
JOIN buildings bld ON r.building_id = bld.id
JOIN room_types rt ON r.room_type_id = rt.id
LEFT JOIN partners p ON b.partner_id = p.id;

-- Свободные номера на текущую дату
CREATE OR REPLACE VIEW available_rooms_view AS
SELECT 
    r.id AS room_id,
    r.room_number,
    r.floor,
    bld.name AS building,
    rt.name AS room_type,
    rt.capacity,
    rt.base_price_per_night,
    r.is_free
FROM rooms r
JOIN buildings bld ON r.building_id = bld.id
JOIN room_types rt ON r.room_type_id = rt.id
WHERE r.is_free = TRUE
  AND NOT EXISTS (
      SELECT 1 FROM bookings b
      WHERE b.room_id = r.id
        AND b.status NOT IN ('отменено', 'выселен')
        AND CURRENT_DATE BETWEEN b.check_in_date AND b.check_out_date
  );

-- Финансовая сводка по месяцам
CREATE OR REPLACE VIEW financial_summary_view AS
SELECT 
    TO_CHAR(check_in_date, 'YYYY-MM') AS year_month,
    COUNT(*) AS total_bookings,
    SUM(accommodation_cost) AS total_accommodation,
    SUM(extra_services_cost) AS total_services,
    SUM(discount_amount) AS total_discounts,
    SUM(total_paid) AS total_paid
FROM bookings
WHERE status IN ('заселен', 'выселен')
GROUP BY TO_CHAR(check_in_date, 'YYYY-MM')
ORDER BY year_month DESC;

-- =====================================================
-- 4. Функции
-- =====================================================
-- Проверка доступности номера на даты
CREATE OR REPLACE FUNCTION is_room_available(
    p_room_id INT,
    p_checkin DATE,
    p_checkout DATE,
    p_booking_id INT DEFAULT NULL
)
RETURNS BOOLEAN AS $$
BEGIN
    IF p_checkout <= p_checkin THEN
        RETURN FALSE;
    END IF;
    IF EXISTS (
        SELECT 1 FROM bookings
        WHERE room_id = p_room_id
          AND status NOT IN ('отменено', 'выселен')
          AND (check_in_date, check_out_date) OVERLAPS (p_checkin, p_checkout)
          AND (p_booking_id IS NULL OR id != p_booking_id)
    ) THEN
        RETURN FALSE;
    END IF;
    RETURN TRUE;
END;
$$ LANGUAGE plpgsql;

-- Расчёт итоговой стоимости со скидкой
CREATE OR REPLACE FUNCTION calculate_total_cost(
    p_base_cost DECIMAL,
    p_discount_percent INT
)
RETURNS DECIMAL AS $$
BEGIN
    RETURN p_base_cost * (1 - p_discount_percent / 100.0);
END;
$$ LANGUAGE plpgsql;

-- =====================================================
-- 5. Хранимые процедуры
-- =====================================================
-- Создание нового бронирования
CREATE OR REPLACE PROCEDURE create_booking_proc(
    IN p_user_id INT,
    IN p_room_id INT,
    IN p_checkin DATE,
    IN p_checkout DATE,
    IN p_accommodation_cost DECIMAL,
    IN p_partner_id INT DEFAULT NULL,
    IN p_notes TEXT DEFAULT NULL
)
LANGUAGE plpgsql AS $$
DECLARE
    v_discount INT;
    v_final_cost DECIMAL;
    v_booking_id INT;
BEGIN
    IF NOT is_room_available(p_room_id, p_checkin, p_checkout, NULL) THEN
        RAISE EXCEPTION 'Room % is not available for selected dates', p_room_id;
    END IF;
    
    v_discount := 0;
    IF p_partner_id IS NOT NULL THEN
        SELECT discount_percent INTO v_discount FROM partners WHERE id = p_partner_id;
    END IF;
    
    v_final_cost := calculate_total_cost(p_accommodation_cost, v_discount);
    
    INSERT INTO bookings (
        user_id, room_id, partner_id,
        check_in_date, check_out_date,
        accommodation_cost, discount_amount, total_paid,
        notes, status
    ) VALUES (
        p_user_id, p_room_id, p_partner_id,
        p_checkin, p_checkout,
        v_final_cost, (p_accommodation_cost - v_final_cost), 0,
        p_notes, 'забронировано'
    )
    RETURNING id INTO v_booking_id;
    
    UPDATE rooms SET is_free = FALSE WHERE id = p_room_id;
END;
$$;

-- Добавление услуги к бронированию
CREATE OR REPLACE PROCEDURE add_service_to_booking_proc(
    IN p_booking_id INT,
    IN p_service_id INT,
    IN p_quantity INT DEFAULT 1,
    IN p_service_date DATE DEFAULT CURRENT_DATE
)
LANGUAGE plpgsql AS $$
DECLARE
    v_service_price DECIMAL;
    v_total_cost DECIMAL;
BEGIN
    SELECT price INTO v_service_price FROM services WHERE id = p_service_id;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Service with id=% not found', p_service_id;
    END IF;
    
    v_total_cost := v_service_price * p_quantity;
    
    INSERT INTO booking_services (booking_id, service_id, quantity, service_date)
    VALUES (p_booking_id, p_service_id, p_quantity, p_service_date);
    
    UPDATE bookings
    SET 
        extra_services_cost = extra_services_cost + v_total_cost,
        total_paid = accommodation_cost + extra_services_cost - discount_amount
    WHERE id = p_booking_id;
END;
$$;

-- =====================================================
-- 6. Триггерные функции и триггеры
-- =====================================================
-- 1. Автоматическое обновление статуса номера при изменении бронирования
CREATE OR REPLACE FUNCTION update_room_status_fn()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'выселен' AND OLD.status != 'выселен' THEN
        UPDATE rooms SET is_free = TRUE WHERE id = NEW.room_id;
    ELSIF NEW.status IN ('забронировано', 'заселен') AND OLD.status NOT IN ('забронировано', 'заселен') THEN
        UPDATE rooms SET is_free = FALSE WHERE id = NEW.room_id;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_room_status
    AFTER UPDATE ON bookings
    FOR EACH ROW
    EXECUTE FUNCTION update_room_status_fn();

-- 2. Проверка дат и предотвращение двойного бронирования
CREATE OR REPLACE FUNCTION validate_booking_dates_fn()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.check_out_date <= NEW.check_in_date THEN
        RAISE EXCEPTION 'Check-out date must be after check-in date';
    END IF;
    
    IF EXISTS (
        SELECT 1 FROM bookings
        WHERE room_id = NEW.room_id
          AND status NOT IN ('отменено', 'выселен')
          AND (check_in_date, check_out_date) OVERLAPS (NEW.check_in_date, NEW.check_out_date)
          AND id != COALESCE(NEW.id, 0)
    ) THEN
        RAISE EXCEPTION 'Room is already booked for these dates';
    END IF;
    
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_validate_dates
    BEFORE INSERT OR UPDATE ON bookings
    FOR EACH ROW
    EXECUTE FUNCTION validate_booking_dates_fn();

-- 3. Логирование изменений бронирований
CREATE OR REPLACE FUNCTION log_booking_changes_fn()
RETURNS TRIGGER AS $$
DECLARE
    v_user_id INT;
BEGIN
    BEGIN
        v_user_id := current_setting('app.user_id')::INT;
    EXCEPTION WHEN OTHERS THEN
        v_user_id := NULL;
    END;
    
    IF TG_OP = 'INSERT' THEN
        INSERT INTO logs (action, table_name, record_id, user_id, changes)
        VALUES ('created', 'bookings', NEW.id, v_user_id, 'New booking');
    ELSIF TG_OP = 'UPDATE' THEN
        INSERT INTO logs (action, table_name, record_id, user_id, changes)
        VALUES ('updated', 'bookings', NEW.id, v_user_id, 
                CONCAT('Status: ', OLD.status, ' → ', NEW.status));
    ELSIF TG_OP = 'DELETE' THEN
        INSERT INTO logs (action, table_name, record_id, user_id, changes)
        VALUES ('deleted', 'bookings', OLD.id, v_user_id, 'Booking deleted');
    END IF;
    
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_log_bookings
    AFTER INSERT OR UPDATE OR DELETE ON bookings
    FOR EACH ROW
    EXECUTE FUNCTION log_booking_changes_fn();

-- 4. Автоматическое добавление уборки при заселении
CREATE OR REPLACE FUNCTION add_cleaning_on_checkin_fn()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'заселен' AND OLD.status != 'заселен' THEN
        INSERT INTO booking_services (booking_id, service_id, service_date)
        SELECT NEW.id, id, NEW.check_in_date
        FROM services
        WHERE name LIKE '%уборка%'
        LIMIT 1;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_add_cleaning
    AFTER UPDATE ON bookings
    FOR EACH ROW
    EXECUTE FUNCTION add_cleaning_on_checkin_fn();

-- 5. Обновление временной метки в неструктурированных данных
CREATE OR REPLACE FUNCTION update_unstructured_modified_fn()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_update_unstructured_modified
    BEFORE UPDATE ON unstructured_data
    FOR EACH ROW
    EXECUTE FUNCTION update_unstructured_modified_fn();

-- =====================================================
-- 7. Тестовые данные (INSERT)
-- =====================================================
INSERT INTO buildings (name, class, floor_count, rooms_per_floor, has_cleaning, has_laundry, has_dry_cleaning, has_restaurant, has_pool, has_sauna) VALUES
('Морской бриз', 5, 10, 20, TRUE, TRUE, TRUE, TRUE, TRUE, TRUE),
('Лесная сказка', 4, 5, 15, TRUE, TRUE, FALSE, TRUE, FALSE, TRUE),
('Горный воздух', 3, 7, 18, TRUE, FALSE, FALSE, FALSE, FALSE, FALSE);

INSERT INTO room_types (name, capacity, base_price_per_night) VALUES
('Стандарт', 2, 4000.00),
('Комфорт', 3, 6000.00),
('Люкс', 4, 9000.00),
('Бизнес', 2, 5500.00),
('Семейный', 4, 7500.00),
('Президентский', 6, 15000.00),
('Эконом', 1, 2500.00);

INSERT INTO rooms (room_type_id, building_id, room_number, floor, is_free) VALUES
(1, 1, '101', 1, TRUE),
(2, 1, '102', 1, FALSE),
(3, 1, '103', 1, TRUE),
(1, 2, '101', 1, FALSE),
(2, 2, '102', 1, TRUE),
(4, 1, '104', 1, FALSE),
(5, 2, '201', 2, TRUE),
(6, 2, '202', 2, FALSE),
(7, 3, '101', 1, TRUE),
(1, 3, '102', 1, FALSE);

INSERT INTO users (first_name, last_name, phone, email, login, password, role, passport_number, can_manage_rooms) VALUES
('Алексей', 'Иванов', '+79161234567', 'alex@mail.ru', 'client1', MD5('pass123'), 'клиент', '4510123456', FALSE),
('Мария', 'Петрова', '+79169876543', 'maria@mail.ru', 'client2', MD5('pass456'), 'клиент', '4510987654', FALSE),
('Анна', 'Админова', '+79160000001', 'admin@hotel.ru', 'admin', MD5('admin123'), 'админ', NULL, TRUE),
('Елена', 'Бухгалтер', '+79160000002', 'buh@hotel.ru', 'buh', MD5('buh123'), 'бухгалтер', NULL, FALSE),
('Сергей', 'Уборщик', '+79160000003', 'service@hotel.ru', 'service', MD5('serv123'), 'сервисный_персонал', NULL, FALSE),
('Дмитрий', 'Сидоров', '+79161234567', 'dmitry@mail.ru', 'client3', MD5('qwerty'), 'клиент', '4520123456', FALSE);

INSERT INTO partners (org_name, notes, discount_percent, contract_number, email, phone, org_type, contact_person) VALUES
('Туры и путешествия', 'Постоянный партнер', 15, 'ДОГ-001', 'tours@mail.ru', '+79991112233', 'турагентство', 'Иванова Анна'),
('IT-Конференции', 'Организация мероприятий', 20, 'ДОГ-002', 'events@itconf.ru', '+79992223344', 'ивент компания', 'Петров Сергей');

INSERT INTO bookings (user_id, room_id, partner_id, extra_services_cost, notes, accommodation_cost, discount_amount, total_paid, status, check_in_date, check_out_date) VALUES
(1, 2, 1, 5000.00, 'Заказан трансфер', 35000.00, 5250.00, 34750.00, 'выселен', '2024-01-15', '2024-01-20'),
(2, 5, NULL, 0.00, NULL, 12000.00, 0.00, 12000.00, 'забронировано', '2024-02-01', '2024-02-03'),
(3, 6, 2, 0.00, NULL, 18000.00, 3600.00, 14400.00, 'заселен', '2024-02-10', '2024-02-13'),
(4, 3, NULL, 0.00, NULL, 9000.00, 0.00, 9000.00, 'забронировано', '2024-02-20', '2024-02-22'),
(5, 8, NULL, 0.00, 'VIP обслуживание', 25000.00, 0.00, 25000.00, 'заселен', '2024-03-01', '2024-03-05'),
(6, 9, 1, 2000.00, NULL, 8000.00, 1200.00, 8800.00, 'забронировано', '2024-03-10', '2024-03-12');

INSERT INTO services (name, type, price, description) VALUES
('Завтрак шведский стол', 'питание', 1500.00, 'Завтрак с 7:00 до 11:00'),
('Химчистка одежды', 'бытовые', 2000.00, 'Срочная химчистка за 24 часа'),
('Трансфер из аэропорта', 'другое', 3000.00, 'Встреча в аэропорту'),
('Бильярд', 'развлечения', 1000.00, 'Час игры'),
('Ежедневная уборка', 'бытовые', 500.00, 'Комплексная уборка номера');

INSERT INTO booking_services (booking_id, service_id, quantity, service_date) VALUES
(1, 1, 2, '2024-01-15'),
(1, 2, 1, '2024-01-16'),
(3, 3, 1, '2024-02-11'),
(6, 5, 1, '2024-03-10');

-- Добавление отзыва в неструктурированные данные
INSERT INTO unstructured_data (data_type, related_entity, entity_id, data, tags) VALUES
('review', 'user', 1, '{"rating": 5, "text": "Отличный сервис, буду рекомендовать друзьям!", "plus": ["чистота", "персонал"], "minus": []}'::JSONB,
 ARRAY['review', 'positive', 'recommendation']);

-- =====================================================
-- 8. Обновление статусов номеров на основании бронирований (на всякий случай)
-- =====================================================
UPDATE rooms SET is_free = FALSE 
WHERE id IN (SELECT room_id FROM bookings WHERE status IN ('забронировано', 'заселен'));

UPDATE rooms SET is_free = TRUE 
WHERE id IN (SELECT room_id FROM bookings WHERE status IN ('выселен', 'отменено'));

-- =====================================================
-- Конец скрипта
-- =====================================================