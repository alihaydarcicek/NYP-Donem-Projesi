-- Seçili veritabanında çalıştırılır (ör. db_<OgrenciNumaraniz> veya oncu_oto_servis).

INSERT IGNORE INTO ustalar (id, ad_soyad, uzmanlik_alani, telefon, aktif)
VALUES
    (1, 'Ahmet Yılmaz', 'Periyodik Bakım ve Mekanik', '0532 100 20 01', 1),
    (2, 'Mehmet Kaya', 'Ağır Motor ve Şanzıman', '0532 100 20 02', 1);

INSERT IGNORE INTO araclar (id, plaka, marka, model, model_yili, musteri_adi, musteri_telefon, son_bakim_km, guncel_km, bakim_periyodu_km, aktif)
VALUES
    (1, '16 ABC 123', 'Volkswagen', 'Passat', 2019, 'Selim Demir', '0505 201 11 11', 62000, 62000, 10000, 1),
    (2, '16 ONC 045', 'Renault', 'Megane', 2020, 'Ayşe Arslan', '0505 202 22 22', 78000, 84500, 10000, 1),
    (3, '34 KLM 789', 'Toyota', 'Corolla', 2021, 'Burak Şahin', '0505 203 33 33', 40000, 43200, 10000, 1),
    (4, '16 YBS 209', 'Ford', 'Focus', 2018, 'Zeynep Koç', '0505 204 44 44', 90000, 102500, 10000, 1),
    (5, '06 PRJ 315', 'Hyundai', 'i20', 2022, 'Emre Çelik', '0505 205 55 55', 20000, 31400, 10000, 1),
    (6, '35 SRV 610', 'Fiat', 'Egea', 2020, 'Deniz Aydın', '0505 206 66 66', 50000, 54000, 10000, 1);

INSERT IGNORE INTO parcalar (id, parca_kodu, parca_adi, birim_fiyat, stok_adedi, aktif)
VALUES
    (1, 'MY-5W30', 'Motor Yağı 5W-30 (4L)', 1250.00, 18, 1),
    (2, 'YF-101', 'Yağ Filtresi', 320.00, 24, 1),
    (3, 'HF-202', 'Hava Filtresi', 290.00, 20, 1),
    (4, 'FB-301', 'Ön Fren Balatası Takımı', 1450.00, 10, 1),
    (5, 'FD-302', 'Fren Diski', 1800.00, 8, 1),
    (6, 'TS-401', 'Triger Seti', 4200.00, 2, 1),
    (7, 'DB-501', 'Debriyaj Baskı Balata Seti', 5600.00, 4, 1),
    (8, 'BJ-601', 'Buji Takımı', 980.00, 14, 1);

INSERT IGNORE INTO servis_kayitlari
    (id, arac_id, usta_id, islem_turu, giris_km, durum, sikayet_aciklama, servis_notu, red_nedeni,
     tahmini_tamir_suresi_saat, tahmini_bitis_tarihi, iscilik_ucreti, parca_toplami, genel_toplam,
     giris_tarihi, tamamlanma_tarihi, teslim_tarihi)
VALUES
    (1, 1, 1, 1, 62000, 4, '10.000 km periyodik bakım talebi', 'Motor yağı, yağ filtresi ve hava filtresi değiştirildi. Genel kontroller yapıldı.', '',
     3, '2026-12-20 13:00:00', 1800.00, 1860.00, 3660.00,
     '2026-12-20 10:00:00', '2026-12-20 12:45:00', NULL),
    (2, 2, 1, 2, 84500, 3, 'Ön frenlerden ses ve titreme geliyor', '', '',
     7, '2026-12-26 17:30:00', 5950.00, 5050.00, 11000.00,
     '2026-12-26 10:30:00', NULL, NULL),
    (3, 3, NULL, 1, 43200, 2, 'Periyodik bakım yaptırmak istiyor', '', 'Periyodik bakım kilometresi dolmadı. Kalan: 6.800 km (Kat edilen: 3.200 / 10.000 km)',
     0, NULL, 0.00, 0.00, 0.00,
     '2026-12-25 14:15:00', NULL, NULL);

INSERT IGNORE INTO servis_parca_kalemleri (id, servis_kaydi_id, parca_id, adet, birim_fiyat, eklenme_tarihi)
VALUES
    (1, 1, 1, 1, 1250.00, '2026-12-20 10:30:00'),
    (2, 1, 2, 1, 320.00, '2026-12-20 10:32:00'),
    (3, 1, 3, 1, 290.00, '2026-12-20 10:35:00'),
    (4, 2, 4, 1, 1450.00, '2026-12-26 11:00:00'),
    (5, 2, 5, 2, 1800.00, '2026-12-26 11:05:00');
