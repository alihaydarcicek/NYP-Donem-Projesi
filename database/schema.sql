-- Seçili veritabanında çalıştırılır (ör. fakülte sunucusunda db_<OgrenciNumaraniz>
-- veya yerelde oncu_oto_servis). Yerel kurulumda gerekirse önce:
-- CREATE DATABASE IF NOT EXISTS oncu_oto_servis CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
-- USE oncu_oto_servis;

CREATE TABLE IF NOT EXISTS araclar (
    id INT NOT NULL AUTO_INCREMENT,
    plaka VARCHAR(20) NOT NULL,
    marka VARCHAR(60) NOT NULL,
    model VARCHAR(60) NOT NULL,
    model_yili INT NOT NULL,
    musteri_adi VARCHAR(120) NOT NULL,
    musteri_telefon VARCHAR(30) NOT NULL DEFAULT '',
    son_bakim_km INT NOT NULL DEFAULT 0,
    guncel_km INT NOT NULL DEFAULT 0,
    bakim_periyodu_km INT NOT NULL DEFAULT 10000,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uk_araclar_plaka (plaka),
    CONSTRAINT chk_araclar_model_yili CHECK (model_yili >= 1950),
    CONSTRAINT chk_araclar_son_bakim_km CHECK (son_bakim_km >= 0),
    CONSTRAINT chk_araclar_guncel_km CHECK (guncel_km >= son_bakim_km),
    CONSTRAINT chk_araclar_bakim_periyodu CHECK (bakim_periyodu_km > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS ustalar (
    id INT NOT NULL AUTO_INCREMENT,
    ad_soyad VARCHAR(120) NOT NULL,
    uzmanlik_alani VARCHAR(150) NOT NULL,
    telefon VARCHAR(30) NOT NULL DEFAULT '',
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uk_ustalar_ad_soyad (ad_soyad)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS parcalar (
    id INT NOT NULL AUTO_INCREMENT,
    parca_kodu VARCHAR(40) NOT NULL,
    parca_adi VARCHAR(150) NOT NULL,
    birim_fiyat DECIMAL(12,2) NOT NULL,
    stok_adedi INT NOT NULL DEFAULT 0,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    olusturma_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uk_parcalar_kod (parca_kodu),
    CONSTRAINT chk_parcalar_birim_fiyat CHECK (birim_fiyat >= 0),
    CONSTRAINT chk_parcalar_stok_adedi CHECK (stok_adedi >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS servis_kayitlari (
    id INT NOT NULL AUTO_INCREMENT,
    arac_id INT NOT NULL,
    usta_id INT NULL,
    islem_turu INT NOT NULL,
    giris_km INT NOT NULL,
    durum INT NOT NULL,
    sikayet_aciklama VARCHAR(500) NOT NULL DEFAULT '',
    servis_notu VARCHAR(1000) NOT NULL DEFAULT '',
    red_nedeni VARCHAR(500) NOT NULL DEFAULT '',
    tahmini_tamir_suresi_saat INT NOT NULL DEFAULT 0,
    tahmini_bitis_tarihi DATETIME NULL,
    iscilik_ucreti DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    parca_toplami DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    genel_toplam DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    giris_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    tamamlanma_tarihi DATETIME NULL,
    teslim_tarihi DATETIME NULL,
    PRIMARY KEY (id),
    KEY idx_servis_arac (arac_id),
    KEY idx_servis_usta (usta_id),
    KEY idx_servis_durum (durum),
    CONSTRAINT fk_servis_arac FOREIGN KEY (arac_id) REFERENCES araclar (id),
    CONSTRAINT fk_servis_usta FOREIGN KEY (usta_id) REFERENCES ustalar (id),
    CONSTRAINT chk_servis_islem_turu CHECK (islem_turu IN (1, 2, 3)),
    CONSTRAINT chk_servis_durum CHECK (durum IN (1, 2, 3, 4, 5)),
    CONSTRAINT chk_servis_giris_km CHECK (giris_km > 0),
    CONSTRAINT chk_servis_sure CHECK (tahmini_tamir_suresi_saat >= 0),
    CONSTRAINT chk_servis_iscilik CHECK (iscilik_ucreti >= 0),
    CONSTRAINT chk_servis_parca_toplami CHECK (parca_toplami >= 0),
    CONSTRAINT chk_servis_genel_toplam CHECK (genel_toplam >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS servis_parca_kalemleri (
    id INT NOT NULL AUTO_INCREMENT,
    servis_kaydi_id INT NOT NULL,
    parca_id INT NOT NULL,
    adet INT NOT NULL,
    birim_fiyat DECIMAL(12,2) NOT NULL,
    eklenme_tarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY idx_spk_servis (servis_kaydi_id),
    KEY idx_spk_parca (parca_id),
    CONSTRAINT fk_spk_servis FOREIGN KEY (servis_kaydi_id) REFERENCES servis_kayitlari (id),
    CONSTRAINT fk_spk_parca FOREIGN KEY (parca_id) REFERENCES parcalar (id),
    CONSTRAINT chk_spk_adet CHECK (adet > 0),
    CONSTRAINT chk_spk_birim_fiyat CHECK (birim_fiyat >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
