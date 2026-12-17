-- 1. Tabel Proyek
CREATE TABLE proyek (
    id_proyek   SERIAL PRIMARY KEY,
    nama_proyek VARCHAR(100) NOT NULL,
    client      VARCHAR(100) NOT NULL,
    budget      NUMERIC(15, 2) NOT NULL DEFAULT 0 CHECK (budget >= 0)
);

INSERT INTO proyek (nama_proyek, client, budget) VALUES
    ('Web Company Profile', 'CV Sejahtera',         8000000),
    ('Sistem Parkir QR',    'Dinas Perhubungan',   15000000),
    ('IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
    ('E-Commerce Startup',  'PT Maju Mundur',     100000000),
    ('AI Fraud Detection',  'Unicorn Fintech',    150000000);

-- 2. Tabel Developer
CREATE TABLE developer (
    id_dev         SERIAL PRIMARY KEY,
    id_proyek      INTEGER NOT NULL REFERENCES proyek(id_proyek) ON DELETE RESTRICT,
    nama_dev       VARCHAR(100) NOT NULL,
    status_kontrak VARCHAR(20) NOT NULL CHECK (status_kontrak IN ('Fulltime', 'Freelance')),
    fitur_selesai  INTEGER NOT NULL DEFAULT 0 CHECK (fitur_selesai >= 0),
    jumlah_bug     INTEGER NOT NULL DEFAULT 0 CHECK (jumlah_bug >= 0)
);

-- 3. Seed 5 Developer
INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) VALUES
    (1, 'Arnold', 'Fulltime',   1, 1),
    (2, 'Bimo',   'Freelance', 2, 2),
    (3, 'Zakhrova',  'Freelance',  3, 3),
	(4, 'Gavrael', 'Fulltime', 4, 4),
	(5, 'Bonardo', 'Freelance', 5, 5);