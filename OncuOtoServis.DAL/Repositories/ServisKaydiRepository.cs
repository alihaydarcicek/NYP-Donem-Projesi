using MySqlConnector;
using OncuOtoServis.Entities.Enums;
using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.DAL.Repositories;

public sealed class ServisKaydiRepository : IServisKaydiRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ServisKaydiRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<ServisKaydi> Listele(string? arama = null, ServisDurumu? durum = null, int? ustaId = null, IslemTuruKodu? islemTuru = null)
    {
        List<ServisKaydi> kayitlar = new List<ServisKaydi>();
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT sk.id, sk.arac_id, sk.usta_id, sk.islem_turu, sk.giris_km, sk.durum,
       sk.sikayet_aciklama, sk.servis_notu, sk.red_nedeni,
       sk.tahmini_tamir_suresi_saat, sk.tahmini_bitis_tarihi,
       sk.iscilik_ucreti, sk.parca_toplami, sk.genel_toplam,
       sk.giris_tarihi, sk.tamamlanma_tarihi, sk.teslim_tarihi,
       a.plaka AS arac_plaka,
       CONCAT(a.marka, ' ', a.model, ' (', a.model_yili, ')') AS arac_bilgi,
       a.musteri_adi AS musteri_adi,
       COALESCE(u.ad_soyad, '-') AS usta_adi
FROM servis_kayitlari sk
INNER JOIN araclar a ON a.id = sk.arac_id
LEFT JOIN ustalar u ON u.id = sk.usta_id
WHERE (@Arama IS NULL OR a.plaka LIKE @AramaLike OR a.musteri_adi LIKE @AramaLike)
  AND (@Durum IS NULL OR sk.durum = @Durum)
  AND (@UstaId IS NULL OR sk.usta_id = @UstaId)
  AND (@IslemTuru IS NULL OR sk.islem_turu = @IslemTuru)
ORDER BY sk.giris_tarihi DESC, sk.id DESC;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        string? temizArama = string.IsNullOrWhiteSpace(arama) ? null : arama.Trim();
        command.Parameters.AddWithValue("@Arama", temizArama != null ? (object)temizArama : DBNull.Value);
        command.Parameters.AddWithValue("@AramaLike", temizArama == null ? DBNull.Value : $"%{temizArama}%");
        command.Parameters.AddWithValue("@Durum", durum.HasValue ? (int)durum.Value : DBNull.Value);
        command.Parameters.AddWithValue("@UstaId", ustaId.HasValue ? (object)ustaId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@IslemTuru", islemTuru.HasValue ? (int)islemTuru.Value : DBNull.Value);

        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            kayitlar.Add(ServisKaydiOku(reader));
        }

        return kayitlar;
    }

    public ServisKaydi? IdIleGetir(int id)
    {
        ServisKaydi? kayit = null;
        using (MySqlConnection connection = _connectionFactory.CreateConnection())
        {
            connection.Open();

            const string sql = @"
SELECT sk.id, sk.arac_id, sk.usta_id, sk.islem_turu, sk.giris_km, sk.durum,
       sk.sikayet_aciklama, sk.servis_notu, sk.red_nedeni,
       sk.tahmini_tamir_suresi_saat, sk.tahmini_bitis_tarihi,
       sk.iscilik_ucreti, sk.parca_toplami, sk.genel_toplam,
       sk.giris_tarihi, sk.tamamlanma_tarihi, sk.teslim_tarihi,
       a.plaka AS arac_plaka,
       CONCAT(a.marka, ' ', a.model, ' (', a.model_yili, ')') AS arac_bilgi,
       a.musteri_adi AS musteri_adi,
       COALESCE(u.ad_soyad, '-') AS usta_adi
FROM servis_kayitlari sk
INNER JOIN araclar a ON a.id = sk.arac_id
LEFT JOIN ustalar u ON u.id = sk.usta_id
WHERE sk.id = @Id;";

            using MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            using MySqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                kayit = ServisKaydiOku(reader);
            }
        }

        if (kayit != null)
        {
            kayit.ParcaKalemleriniYukle(ParcaKalemleriniGetir(kayit.Id));
        }

        return kayit;
    }

    public bool AracinAktifKaydiVarMi(int aracId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT COUNT(1)
FROM servis_kayitlari
WHERE arac_id = @AracId AND durum IN (1, 3);";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@AracId", aracId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public List<ServisKaydi> UstaninAktifKayitlariniGetir(int ustaId)
    {
        return Listele(durum: ServisDurumu.Islemde, ustaId: ustaId);
    }

    public int Ekle(ServisKaydi kayit)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
INSERT INTO servis_kayitlari
    (arac_id, usta_id, islem_turu, giris_km, durum, sikayet_aciklama, servis_notu, red_nedeni,
     tahmini_tamir_suresi_saat, tahmini_bitis_tarihi, iscilik_ucreti, parca_toplami, genel_toplam, giris_tarihi)
VALUES
    (@AracId, @UstaId, @IslemTuru, @GirisKm, @Durum, @SikayetAciklama, @ServisNotu, @RedNedeni,
     @TahminiSure, @TahminiBitis, @IscilikUcreti, @ParcaToplami, @GenelToplam, @GirisTarihi);
SELECT LAST_INSERT_ID();";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@AracId", kayit.AracId);
        command.Parameters.AddWithValue("@UstaId", kayit.UstaId.HasValue ? (object)kayit.UstaId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@IslemTuru", (int)kayit.IslemTuru);
        command.Parameters.AddWithValue("@GirisKm", kayit.GirisKm);
        command.Parameters.AddWithValue("@Durum", (int)kayit.Durum);
        command.Parameters.AddWithValue("@SikayetAciklama", kayit.SikayetAciklama);
        command.Parameters.AddWithValue("@ServisNotu", kayit.ServisNotu);
        command.Parameters.AddWithValue("@RedNedeni", kayit.RedNedeni);
        command.Parameters.AddWithValue("@TahminiSure", kayit.TahminiTamirSuresiSaat);
        command.Parameters.AddWithValue("@TahminiBitis", kayit.TahminiBitisTarihi.HasValue ? (object)kayit.TahminiBitisTarihi.Value : DBNull.Value);
        command.Parameters.AddWithValue("@IscilikUcreti", kayit.IscilikUcreti);
        command.Parameters.AddWithValue("@ParcaToplami", kayit.ParcaToplami);
        command.Parameters.AddWithValue("@GenelToplam", kayit.GenelToplam);
        command.Parameters.AddWithValue("@GirisTarihi", kayit.GirisTarihi);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void UstaAtaVeIslemeAl(ServisKaydi kayit)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
UPDATE servis_kayitlari
SET usta_id = @UstaId,
    durum = @Durum,
    tahmini_tamir_suresi_saat = @TahminiSure,
    tahmini_bitis_tarihi = @TahminiBitis,
    iscilik_ucreti = @IscilikUcreti,
    genel_toplam = @GenelToplam
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", kayit.Id);
        command.Parameters.AddWithValue("@UstaId", kayit.UstaId.HasValue ? (object)kayit.UstaId.Value : DBNull.Value);
        command.Parameters.AddWithValue("@Durum", (int)kayit.Durum);
        command.Parameters.AddWithValue("@TahminiSure", kayit.TahminiTamirSuresiSaat);
        command.Parameters.AddWithValue("@TahminiBitis", kayit.TahminiBitisTarihi.HasValue ? (object)kayit.TahminiBitisTarihi.Value : DBNull.Value);
        command.Parameters.AddWithValue("@IscilikUcreti", kayit.IscilikUcreti);
        command.Parameters.AddWithValue("@GenelToplam", kayit.GenelToplam);
        command.ExecuteNonQuery();
    }

    public List<ServisParcaKalemi> ParcaKalemleriniGetir(int servisKaydiId)
    {
        List<ServisParcaKalemi> kalemler = new List<ServisParcaKalemi>();
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT spk.id, spk.servis_kaydi_id, spk.parca_id, p.parca_kodu, p.parca_adi,
       spk.adet, spk.birim_fiyat, spk.eklenme_tarihi
FROM servis_parca_kalemleri spk
INNER JOIN parcalar p ON p.id = spk.parca_id
WHERE spk.servis_kaydi_id = @ServisKaydiId
ORDER BY spk.eklenme_tarihi ASC, spk.id ASC;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ServisKaydiId", servisKaydiId);

        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            kalemler.Add(ServisParcaKalemi.VeritabanindanOlustur(
                reader.GetInt32("id"),
                reader.GetInt32("servis_kaydi_id"),
                reader.GetInt32("parca_id"),
                reader.GetString("parca_kodu"),
                reader.GetString("parca_adi"),
                reader.GetInt32("adet"),
                reader.GetDecimal("birim_fiyat"),
                reader.GetDateTime("eklenme_tarihi")));
        }

        return kalemler;
    }

    public ServisParcaKalemi? ParcaKalemiIdIleGetir(int kalemId)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT spk.id, spk.servis_kaydi_id, spk.parca_id, p.parca_kodu, p.parca_adi,
       spk.adet, spk.birim_fiyat, spk.eklenme_tarihi
FROM servis_parca_kalemleri spk
INNER JOIN parcalar p ON p.id = spk.parca_id
WHERE spk.id = @KalemId;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@KalemId", kalemId);

        using MySqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return ServisParcaKalemi.VeritabanindanOlustur(
            reader.GetInt32("id"),
            reader.GetInt32("servis_kaydi_id"),
            reader.GetInt32("parca_id"),
            reader.GetString("parca_kodu"),
            reader.GetString("parca_adi"),
            reader.GetInt32("adet"),
            reader.GetDecimal("birim_fiyat"),
            reader.GetDateTime("eklenme_tarihi"));
    }

    public int ParcaEkleVeStokDus(ServisKaydi kayit, ServisParcaKalemi kalem)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();
        using MySqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string stokSql = @"
UPDATE parcalar
SET stok_adedi = stok_adedi - @Adet
WHERE id = @ParcaId AND aktif = 1 AND stok_adedi >= @Adet;";

            using (MySqlCommand stokCmd = new MySqlCommand(stokSql, connection, transaction))
            {
                stokCmd.Parameters.AddWithValue("@ParcaId", kalem.ParcaId);
                stokCmd.Parameters.AddWithValue("@Adet", kalem.Adet);
                int etkilenen = stokCmd.ExecuteNonQuery();
                if (etkilenen == 0)
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Yetersiz stok veya pasif parça nedeniyle işlem geri alındı.");
                }
            }

            int kalemId;
            const string insertSql = @"
INSERT INTO servis_parca_kalemleri (servis_kaydi_id, parca_id, adet, birim_fiyat, eklenme_tarihi)
VALUES (@ServisKaydiId, @ParcaId, @Adet, @BirimFiyat, @EklenmeTarihi);
SELECT LAST_INSERT_ID();";

            using (MySqlCommand insertCmd = new MySqlCommand(insertSql, connection, transaction))
            {
                insertCmd.Parameters.AddWithValue("@ServisKaydiId", kalem.ServisKaydiId);
                insertCmd.Parameters.AddWithValue("@ParcaId", kalem.ParcaId);
                insertCmd.Parameters.AddWithValue("@Adet", kalem.Adet);
                insertCmd.Parameters.AddWithValue("@BirimFiyat", kalem.BirimFiyat);
                insertCmd.Parameters.AddWithValue("@EklenmeTarihi", kalem.EklenmeTarihi);
                kalemId = Convert.ToInt32(insertCmd.ExecuteScalar());
            }

            ServisMaliyetGuncelleKomutu(connection, transaction, kayit);
            transaction.Commit();
            return kalemId;
        }
        catch
        {
            if (transaction.Connection != null)
            {
                transaction.Rollback();
            }

            throw;
        }
    }

    public void ParcaCikarVeStokIadeEt(ServisKaydi kayit, int kalemId, int parcaId, int iadeAdet)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();
        using MySqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string deleteSql = @"
DELETE FROM servis_parca_kalemleri
WHERE id = @KalemId AND servis_kaydi_id = @ServisKaydiId;";

            using (MySqlCommand deleteCmd = new MySqlCommand(deleteSql, connection, transaction))
            {
                deleteCmd.Parameters.AddWithValue("@KalemId", kalemId);
                deleteCmd.Parameters.AddWithValue("@ServisKaydiId", kayit.Id);
                int silinen = deleteCmd.ExecuteNonQuery();
                if (silinen == 0)
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Silinecek parça kalemi bulunamadı.");
                }
            }

            const string stokSql = @"
UPDATE parcalar
SET stok_adedi = stok_adedi + @IadeAdet
WHERE id = @ParcaId;";

            using (MySqlCommand stokCmd = new MySqlCommand(stokSql, connection, transaction))
            {
                stokCmd.Parameters.AddWithValue("@IadeAdet", iadeAdet);
                stokCmd.Parameters.AddWithValue("@ParcaId", parcaId);
                stokCmd.ExecuteNonQuery();
            }

            ServisMaliyetGuncelleKomutu(connection, transaction, kayit);
            transaction.Commit();
        }
        catch
        {
            if (transaction.Connection != null)
            {
                transaction.Rollback();
            }

            throw;
        }
    }

    public void TamamlaVeAracKmGuncelle(ServisKaydi kayit, Arac arac)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();
        using MySqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string servisSql = @"
UPDATE servis_kayitlari
SET durum = @Durum,
    servis_notu = @ServisNotu,
    tamamlanma_tarihi = @TamamlanmaTarihi
WHERE id = @Id;";

            using (MySqlCommand servisCmd = new MySqlCommand(servisSql, connection, transaction))
            {
                servisCmd.Parameters.AddWithValue("@Id", kayit.Id);
                servisCmd.Parameters.AddWithValue("@Durum", (int)kayit.Durum);
                servisCmd.Parameters.AddWithValue("@ServisNotu", kayit.ServisNotu);
                servisCmd.Parameters.AddWithValue("@TamamlanmaTarihi", kayit.TamamlanmaTarihi.HasValue ? (object)kayit.TamamlanmaTarihi.Value : DBNull.Value);
                servisCmd.ExecuteNonQuery();
            }

            const string aracSql = @"
UPDATE araclar
SET guncel_km = @GuncelKm,
    son_bakim_km = @SonBakimKm
WHERE id = @AracId;";

            using (MySqlCommand aracCmd = new MySqlCommand(aracSql, connection, transaction))
            {
                aracCmd.Parameters.AddWithValue("@AracId", arac.Id);
                aracCmd.Parameters.AddWithValue("@GuncelKm", arac.GuncelKm);
                aracCmd.Parameters.AddWithValue("@SonBakimKm", arac.SonBakimKm);
                aracCmd.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            if (transaction.Connection != null)
            {
                transaction.Rollback();
            }

            throw;
        }
    }

    public void TeslimEt(ServisKaydi kayit)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
UPDATE servis_kayitlari
SET durum = @Durum,
    teslim_tarihi = @TeslimTarihi
WHERE id = @Id AND durum = 4;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", kayit.Id);
        command.Parameters.AddWithValue("@Durum", (int)kayit.Durum);
        command.Parameters.AddWithValue("@TeslimTarihi", kayit.TeslimTarihi.HasValue ? (object)kayit.TeslimTarihi.Value : DBNull.Value);
        int etkilenen = command.ExecuteNonQuery();
        if (etkilenen == 0)
        {
            throw new InvalidOperationException("Araç teslim edilemedi. Kayıt tamamlandı durumunda değil veya daha önce teslim edilmiş.");
        }
    }

    public void KaydiReddetVeParcalariIadeEt(ServisKaydi kayit)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();
        using MySqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string iadeSql = @"
UPDATE parcalar p
INNER JOIN (
    SELECT parca_id, SUM(adet) AS toplam_adet
    FROM servis_parca_kalemleri
    WHERE servis_kaydi_id = @ServisKaydiId
    GROUP BY parca_id
) spk ON spk.parca_id = p.id
SET p.stok_adedi = p.stok_adedi + spk.toplam_adet;";

            using (MySqlCommand iadeCmd = new MySqlCommand(iadeSql, connection, transaction))
            {
                iadeCmd.Parameters.AddWithValue("@ServisKaydiId", kayit.Id);
                iadeCmd.ExecuteNonQuery();
            }

            const string silSql = "DELETE FROM servis_parca_kalemleri WHERE servis_kaydi_id = @ServisKaydiId;";
            using (MySqlCommand silCmd = new MySqlCommand(silSql, connection, transaction))
            {
                silCmd.Parameters.AddWithValue("@ServisKaydiId", kayit.Id);
                silCmd.ExecuteNonQuery();
            }

            const string guncelleSql = @"
UPDATE servis_kayitlari
SET durum = @Durum,
    usta_id = NULL,
    red_nedeni = @RedNedeni,
    tahmini_tamir_suresi_saat = 0,
    tahmini_bitis_tarihi = NULL,
    iscilik_ucreti = 0,
    parca_toplami = 0,
    genel_toplam = 0
WHERE id = @Id AND durum = 1;";

            using (MySqlCommand guncelleCmd = new MySqlCommand(guncelleSql, connection, transaction))
            {
                guncelleCmd.Parameters.AddWithValue("@Id", kayit.Id);
                guncelleCmd.Parameters.AddWithValue("@Durum", (int)kayit.Durum);
                guncelleCmd.Parameters.AddWithValue("@RedNedeni", kayit.RedNedeni);
                int etkilenen = guncelleCmd.ExecuteNonQuery();
                if (etkilenen == 0)
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Yalnızca 'Kabul Edildi' durumundaki kayıt iptal edilebilir.");
                }
            }

            transaction.Commit();
        }
        catch
        {
            if (transaction.Connection != null)
            {
                transaction.Rollback();
            }

            throw;
        }
    }

    private static void ServisMaliyetGuncelleKomutu(MySqlConnection connection, MySqlTransaction transaction, ServisKaydi kayit)
    {
        const string sql = @"
UPDATE servis_kayitlari
SET tahmini_tamir_suresi_saat = @TahminiSure,
    tahmini_bitis_tarihi = @TahminiBitis,
    iscilik_ucreti = @IscilikUcreti,
    parca_toplami = @ParcaToplami,
    genel_toplam = @GenelToplam
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@Id", kayit.Id);
        command.Parameters.AddWithValue("@TahminiSure", kayit.TahminiTamirSuresiSaat);
        command.Parameters.AddWithValue("@TahminiBitis", kayit.TahminiBitisTarihi.HasValue ? (object)kayit.TahminiBitisTarihi.Value : DBNull.Value);
        command.Parameters.AddWithValue("@IscilikUcreti", kayit.IscilikUcreti);
        command.Parameters.AddWithValue("@ParcaToplami", kayit.ParcaToplami);
        command.Parameters.AddWithValue("@GenelToplam", kayit.GenelToplam);
        command.ExecuteNonQuery();
    }

    private static ServisKaydi ServisKaydiOku(MySqlDataReader reader)
    {
        int ustaOrd = reader.GetOrdinal("usta_id");
        int bitisOrd = reader.GetOrdinal("tahmini_bitis_tarihi");
        int tamOrd = reader.GetOrdinal("tamamlanma_tarihi");
        int teslimOrd = reader.GetOrdinal("teslim_tarihi");

        return ServisKaydi.VeritabanindanOlustur(
            reader.GetInt32("id"),
            reader.GetInt32("arac_id"),
            reader.IsDBNull(ustaOrd) ? null : reader.GetInt32(ustaOrd),
            (IslemTuruKodu)reader.GetInt32("islem_turu"),
            reader.GetInt32("giris_km"),
            (ServisDurumu)reader.GetInt32("durum"),
            reader.GetString("sikayet_aciklama"),
            reader.GetString("servis_notu"),
            reader.GetString("red_nedeni"),
            reader.GetInt32("tahmini_tamir_suresi_saat"),
            reader.IsDBNull(bitisOrd) ? null : reader.GetDateTime(bitisOrd),
            reader.GetDecimal("iscilik_ucreti"),
            reader.GetDecimal("parca_toplami"),
            reader.GetDecimal("genel_toplam"),
            reader.GetDateTime("giris_tarihi"),
            reader.IsDBNull(tamOrd) ? null : reader.GetDateTime(tamOrd),
            reader.IsDBNull(teslimOrd) ? null : reader.GetDateTime(teslimOrd),
            reader.GetString("arac_plaka"),
            reader.GetString("arac_bilgi"),
            reader.GetString("musteri_adi"),
            reader.GetString("usta_adi"));
    }
}
