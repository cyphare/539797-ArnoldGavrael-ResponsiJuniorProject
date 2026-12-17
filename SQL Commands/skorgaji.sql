-- 1. Hitung Skor Performa Developer (Fulltime vs Freelance)
CREATE OR REPLACE FUNCTION hitung_skor_developer(
    p_status_kontrak VARCHAR,
    p_fitur_selesai  INT,
    p_jumlah_bug     INT
)
RETURNS INT AS $$
DECLARE
    v_skor NUMERIC;
BEGIN
    IF LOWER(p_status_kontrak) = 'fulltime' THEN
        RETURN GREATEST(0, (10 * p_fitur_selesai) - (5 * p_jumlah_bug));
    ELSE
        IF p_fitur_selesai <= 0 THEN
            RETURN 0;
        END IF;
        v_skor := ROUND(100.0 * (1.0 - ((2.0 * p_jumlah_bug) / (3.0 * p_fitur_selesai))));
        RETURN GREATEST(0, v_skor::INT);
    END IF;
END;
$$ LANGUAGE plpgsql;

-- 2. Hitung Total Gaji Developer
CREATE OR REPLACE FUNCTION hitung_gaji_developer(
    p_status_kontrak VARCHAR,
    p_fitur_selesai  INT,
    p_jumlah_bug     INT
)
RETURNS NUMERIC AS $$
DECLARE
    v_skor INT;
BEGIN
    v_skor := hitung_skor_developer(p_status_kontrak, p_fitur_selesai, p_jumlah_bug);

    IF LOWER(p_status_kontrak) = 'fulltime' THEN
        RETURN 5000000 + (v_skor * 20000);
    ELSE
        IF v_skor >= 80 THEN
            RETURN 500000 * p_fitur_selesai;
        ELSIF v_skor >= 50 THEN
            RETURN 400000 * p_fitur_selesai;
        ELSE
            RETURN 250000 * p_fitur_selesai;
        END IF;
    END IF;
END;
$$ LANGUAGE plpgsql;

-- 3. Hitung Total Gaji Proyek Saat Ini
CREATE OR REPLACE FUNCTION hitung_total_gaji_proyek(
    p_id_proyek      INT,
    p_exclude_dev_id INT DEFAULT NULL
)
RETURNS NUMERIC AS $$
DECLARE
    v_total NUMERIC;
BEGIN
    SELECT COALESCE(SUM(hitung_gaji_developer(d.status_kontrak, d.fitur_selesai, d.jumlah_bug)), 0)
    INTO v_total
    FROM public.developer d
    WHERE d.id_proyek = p_id_proyek
      AND (p_exclude_dev_id IS NULL OR d.id_dev <> p_exclude_dev_id);

    RETURN v_total;
END;
$$ LANGUAGE plpgsql;

-- 4. Cek Apakah Budget Proyek Mencukupi
CREATE OR REPLACE FUNCTION cek_budget_proyek(
    p_id_proyek      INT,
    p_gaji_baru      NUMERIC,
    p_exclude_dev_id INT DEFAULT NULL
)
RETURNS BOOLEAN AS $$
DECLARE
    v_budget     NUMERIC;
    v_total_lain NUMERIC;
BEGIN
    SELECT budget INTO v_budget FROM public.proyek WHERE id_proyek = p_id_proyek;
    IF v_budget IS NULL THEN
        RETURN FALSE;
    END IF;

    v_total_lain := hitung_total_gaji_proyek(p_id_proyek, p_exclude_dev_id);
    RETURN (v_total_lain + p_gaji_baru) <= v_budget;
END;
$$ LANGUAGE plpgsql;

-- 5. Stored Functions CRUD
CREATE OR REPLACE FUNCTION dev_select()
RETURNS TABLE (
    "ID"             INT,
    "ID_Proyek"      INT,
    "Nama Developer" VARCHAR(100),
    "Proyek"         VARCHAR(100),
    "Status Kontrak" VARCHAR(20),
    "Fitur Selesai"  INT,
    "Jumlah Bug"     INT,
    "Skor"           INT,
    "Total Gaji"     NUMERIC
) AS $$
BEGIN
    RETURN QUERY
    SELECT
        d.id_dev,
        d.id_proyek,
        d.nama_dev,
        p.nama_proyek,
        d.status_kontrak,
        d.fitur_selesai,
        d.jumlah_bug,
        hitung_skor_developer(d.status_kontrak, d.fitur_selesai, d.jumlah_bug),
        hitung_gaji_developer(d.status_kontrak, d.fitur_selesai, d.jumlah_bug)
    FROM public.developer d
    INNER JOIN public.proyek p ON d.id_proyek = p.id_proyek
    ORDER BY d.id_dev;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION dev_insert(
    _id_proyek      INT,
    _nama_dev       VARCHAR,
    _status_kontrak VARCHAR,
    _fitur_selesai  INT,
    _jumlah_bug     INT
)
RETURNS INT AS $$
BEGIN
    INSERT INTO public.developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
    VALUES (_id_proyek, _nama_dev, _status_kontrak, _fitur_selesai, _jumlah_bug);
    RETURN 1;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION dev_update(
    _id_dev         INT,
    _id_proyek      INT,
    _nama_dev       VARCHAR,
    _status_kontrak VARCHAR,
    _fitur_selesai  INT,
    _jumlah_bug     INT
)
RETURNS INT AS $$
BEGIN
    UPDATE public.developer
    SET id_proyek      = _id_proyek,
        nama_dev       = _nama_dev,
        status_kontrak = _status_kontrak,
        fitur_selesai  = _fitur_selesai,
        jumlah_bug     = _jumlah_bug
    WHERE id_dev = _id_dev;

    RETURN CASE WHEN FOUND THEN 1 ELSE 0 END;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION dev_delete(_id_dev INT)
RETURNS INT AS $$
BEGIN
    DELETE FROM public.developer WHERE id_dev = _id_dev;
    RETURN CASE WHEN FOUND THEN 1 ELSE 0 END;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$ LANGUAGE plpgsql;
