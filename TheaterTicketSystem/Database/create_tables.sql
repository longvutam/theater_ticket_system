-- =====================================================
-- HE THONG BAN VE NHA HAT - Database Schema
-- PostgreSQL
-- =====================================================

-- Xoa bang neu da ton tai (thu tu nguoc lai de tranh loi FK)
DROP TABLE IF EXISTS seat_assignments CASCADE;
DROP TABLE IF EXISTS bookings CASCADE;
DROP TABLE IF EXISTS performances CASCADE;
DROP TABLE IF EXISTS seat_types CASCADE;

-- =====================================================
-- Bang 1: seat_types - Loai ghe
-- =====================================================
CREATE TABLE seat_types (
    id          SERIAL PRIMARY KEY,
    name        VARCHAR(50)    NOT NULL,   -- 'Ghe thuong', 'Ghe VIP', 'Ghe doi'
    price       DECIMAL(12,2)  NOT NULL,   -- Don gia moi ghe
    description VARCHAR(200)
);

-- Du lieu mac dinh cho loai ghe
INSERT INTO seat_types (name, price, description) VALUES
    (N'Ghế thường',  150000, N'Ghế thường, vị trí tiêu chuẩn'),
    (N'Ghế VIP',     350000, N'Ghế VIP, vị trí hàng đầu, dịch vụ cao cấp'),
    (N'Ghế đôi',     500000, N'Ghế đôi, dành cho 2 người, vị trí đặc biệt');

-- =====================================================
-- Bang 2: performances - Suat dien
-- =====================================================
CREATE TABLE performances (
    id               SERIAL PRIMARY KEY,
    play_name        VARCHAR(200)  NOT NULL,             -- Ten vo dien
    start_time       TIMESTAMP     NOT NULL,             -- Thoi gian bat dau
    duration_minutes INTEGER       NOT NULL CHECK (duration_minutes > 0), -- Thoi luong (phut)
    venue            VARCHAR(200)  DEFAULT N'Nhà hát lớn',  -- Dia diem
    description      TEXT,                               -- Mo ta
    total_seats      INTEGER       NOT NULL DEFAULT 100, -- Tong so ghe (10x10)
    created_at       TIMESTAMP     DEFAULT CURRENT_TIMESTAMP
);

-- =====================================================
-- Bang 3: bookings - Dat ve
-- =====================================================
CREATE TABLE bookings (
    id               SERIAL PRIMARY KEY,
    performance_id   INTEGER       NOT NULL REFERENCES performances(id) ON DELETE CASCADE,
    customer_name    VARCHAR(200)  NOT NULL,             -- Ten khach hang
    customer_phone   VARCHAR(20),                        -- So dien thoai
    seat_type_id     INTEGER       NOT NULL REFERENCES seat_types(id),
    quantity         INTEGER       NOT NULL CHECK (quantity > 0), -- So luong ve
    total_amount     DECIMAL(12,2) NOT NULL,             -- Tong tien
    booking_date     TIMESTAMP     DEFAULT CURRENT_TIMESTAMP,
    status           VARCHAR(20)   DEFAULT 'pending'     -- 'pending', 'confirmed', 'cancelled'
                     CHECK (status IN ('pending', 'confirmed', 'cancelled'))
);

-- =====================================================
-- Bang 4: seat_assignments - Gan ghe
-- =====================================================
CREATE TABLE seat_assignments (
    id             SERIAL PRIMARY KEY,
    booking_id     INTEGER      NOT NULL REFERENCES bookings(id) ON DELETE CASCADE,
    performance_id INTEGER      NOT NULL REFERENCES performances(id) ON DELETE CASCADE,
    seat_row       CHAR(1)      NOT NULL CHECK (seat_row BETWEEN 'A' AND 'J'), -- Hang A-J
    seat_col       INTEGER      NOT NULL CHECK (seat_col BETWEEN 1 AND 10),    -- Cot 1-10
    assigned_at    TIMESTAMP    DEFAULT CURRENT_TIMESTAMP,

    -- Moi ghe chi duoc dat 1 lan trong 1 suat dien
    UNIQUE (performance_id, seat_row, seat_col)
);

-- =====================================================
-- Indexes de tang hieu suat truy van
-- =====================================================
CREATE INDEX idx_performances_start_time ON performances(start_time);
CREATE INDEX idx_performances_play_name  ON performances(play_name);
CREATE INDEX idx_bookings_performance    ON bookings(performance_id);
CREATE INDEX idx_bookings_customer       ON bookings(customer_name);
CREATE INDEX idx_seat_assignments_booking     ON seat_assignments(booking_id);
CREATE INDEX idx_seat_assignments_performance ON seat_assignments(performance_id);

-- =====================================================
-- Du lieu mau de test
-- =====================================================
INSERT INTO performances (play_name, start_time, duration_minutes, venue, description) VALUES
    (N'Romeo và Juliet',     '2026-04-01 19:30:00', 120, N'Nhà hát lớn Hà Nội',   N'Vở kịch kinh điển của Shakespeare'),
    (N'Tiếng trống Mê Linh', '2026-04-05 20:00:00',  90, N'Nhà hát Tuổi Trẻ',     N'Tuồng cổ Việt Nam'),
    (N'Hamlet',              '2026-04-10 19:00:00', 150, N'Nhà hát lớn Hà Nội',   N'Bi kịch nổi tiếng của Shakespeare'),
    (N'Dế Mèn Phiêu Lưu Ký','2026-04-15 14:00:00',  60, N'Nhà hát Kịch Việt Nam', N'Vở diễn thiếu nhi');
