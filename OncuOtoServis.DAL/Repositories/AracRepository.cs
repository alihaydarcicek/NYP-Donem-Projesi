using MySqlConnector;
using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.DAL.Repositories;

public sealed class AracRepository : IAracRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public AracRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Arac> Listele(string? arama = null, bool sadeceAktif = true)
    {
        List<Arac> araclar = new List<Arac>();
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        string sql = @"
SELECT id, plaka, marka, model, model_yili, musteri_adi, musteri_telefon,
       son_bakim_km, guncel_km, bakim_periyodu_km, aktif, olusturma_tarihi
FROM araclar
WHERE (@SadeceAktif = 0 OR aktif = 1)
  AND (@Arama IS NULL OR plaka LIKE @AramaLike OR musteri_adi LIKE @AramaLike OR marka LIKE @AramaLike OR model LIKE @AramaLike)
ORDER BY plaka ASC;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        string? temizArama = string.IsNullOrWhiteSpace(arama) ? null : arama.Trim();
        command.Parameters.AddWithValue("@SadeceAktif", sadeceAktif ? 1 : 0);
        command.Parameters.AddWithValue("@Arama", temizArama != null ? (object)temizArama : DBNull.Value);
        command.Parameters.AddWithValue("@AramaLike", temizArama == null ? DBNull.Value : $"%{temizArama}%");

        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            araclar.Add(AracOku(reader));
        }

        return araclar;
    }

    public Arac? IdIleGetir(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT id, plaka, marka, model, model_yili, musteri_adi, musteri_telefon,
       son_bakim_km, guncel_km, bakim_periyodu_km, aktif, olusturma_tarihi
FROM araclar
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using MySqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? AracOku(reader) : null;
    }

    public Arac? PlakaIleGetir(string plaka)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT id, plaka, marka, model, model_yili, musteri_adi, musteri_telefon,
       son_bakim_km, guncel_km, bakim_periyodu_km, aktif, olusturma_tarihi
FROM araclar
WHERE plaka = @Plaka;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Plaka", Arac.PlakaNormalizeEt(plaka));

        using MySqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? AracOku(reader) : null;
    }

    public int Ekle(Arac arac)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
INSERT INTO araclar
    (plaka, marka, model, model_yili, musteri_adi, musteri_telefon, son_bakim_km, guncel_km, bakim_periyodu_km, aktif, olusturma_tarihi)
VALUES
    (@Plaka, @Marka, @Model, @ModelYili, @MusteriAdi, @MusteriTelefon, @SonBakimKm, @GuncelKm, @BakimPeriyoduKm, @Aktif, @OlusturmaTarihi);
SELECT LAST_INSERT_ID();";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Plaka", arac.Plaka);
        command.Parameters.AddWithValue("@Marka", arac.Marka);
        command.Parameters.AddWithValue("@Model", arac.Model);
        command.Parameters.AddWithValue("@ModelYili", arac.ModelYili);
        command.Parameters.AddWithValue("@MusteriAdi", arac.MusteriAdi);
        command.Parameters.AddWithValue("@MusteriTelefon", arac.MusteriTelefon);
        command.Parameters.AddWithValue("@SonBakimKm", arac.SonBakimKm);
        command.Parameters.AddWithValue("@GuncelKm", arac.GuncelKm);
        command.Parameters.AddWithValue("@BakimPeriyoduKm", arac.BakimPeriyoduKm);
        command.Parameters.AddWithValue("@Aktif", arac.Aktif ? 1 : 0);
        command.Parameters.AddWithValue("@OlusturmaTarihi", arac.OlusturmaTarihi);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Guncelle(Arac arac)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
UPDATE araclar
SET plaka = @Plaka,
    marka = @Marka,
    model = @Model,
    model_yili = @ModelYili,
    musteri_adi = @MusteriAdi,
    musteri_telefon = @MusteriTelefon,
    son_bakim_km = @SonBakimKm,
    guncel_km = @GuncelKm,
    bakim_periyodu_km = @BakimPeriyoduKm,
    aktif = @Aktif
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", arac.Id);
        command.Parameters.AddWithValue("@Plaka", arac.Plaka);
        command.Parameters.AddWithValue("@Marka", arac.Marka);
        command.Parameters.AddWithValue("@Model", arac.Model);
        command.Parameters.AddWithValue("@ModelYili", arac.ModelYili);
        command.Parameters.AddWithValue("@MusteriAdi", arac.MusteriAdi);
        command.Parameters.AddWithValue("@MusteriTelefon", arac.MusteriTelefon);
        command.Parameters.AddWithValue("@SonBakimKm", arac.SonBakimKm);
        command.Parameters.AddWithValue("@GuncelKm", arac.GuncelKm);
        command.Parameters.AddWithValue("@BakimPeriyoduKm", arac.BakimPeriyoduKm);
        command.Parameters.AddWithValue("@Aktif", arac.Aktif ? 1 : 0);
        command.ExecuteNonQuery();
    }

    public void KmGuncelle(int aracId, int guncelKm, int? sonBakimKm)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
UPDATE araclar
SET guncel_km = @GuncelKm,
    son_bakim_km = COALESCE(@SonBakimKm, son_bakim_km)
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", aracId);
        command.Parameters.AddWithValue("@GuncelKm", guncelKm);
        command.Parameters.AddWithValue("@SonBakimKm", sonBakimKm.HasValue ? (object)sonBakimKm.Value : DBNull.Value);
        command.ExecuteNonQuery();
    }

    public void PasifeAl(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE araclar SET aktif = 0 WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void AktifEt(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE araclar SET aktif = 1 WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static Arac AracOku(MySqlDataReader reader)
    {
        return Arac.VeritabanindanOlustur(
            reader.GetInt32("id"),
            reader.GetString("plaka"),
            reader.GetString("marka"),
            reader.GetString("model"),
            reader.GetInt32("model_yili"),
            reader.GetString("musteri_adi"),
            reader.GetString("musteri_telefon"),
            reader.GetInt32("son_bakim_km"),
            reader.GetInt32("guncel_km"),
            reader.GetInt32("bakim_periyodu_km"),
            reader.GetBoolean("aktif"),
            reader.GetDateTime("olusturma_tarihi"));
    }
}
