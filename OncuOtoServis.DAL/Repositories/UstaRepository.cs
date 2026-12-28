using MySqlConnector;
using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.DAL.Repositories;

public sealed class UstaRepository : IUstaRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UstaRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Usta> Listele(bool sadeceAktif = true)
    {
        List<Usta> ustalar = new List<Usta>();
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT u.id, u.ad_soyad, u.uzmanlik_alani, u.telefon, u.aktif, u.olusturma_tarihi,
       COUNT(sk.id) AS aktif_arac_sayisi,
       COALESCE(SUM(sk.tahmini_tamir_suresi_saat), 0) AS toplam_tahmini_saat
FROM ustalar u
LEFT JOIN servis_kayitlari sk ON sk.usta_id = u.id AND sk.durum = 3
WHERE (@SadeceAktif = 0 OR u.aktif = 1)
GROUP BY u.id, u.ad_soyad, u.uzmanlik_alani, u.telefon, u.aktif, u.olusturma_tarihi
ORDER BY u.id ASC;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SadeceAktif", sadeceAktif ? 1 : 0);

        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            ustalar.Add(UstaOku(reader));
        }

        return ustalar;
    }

    public Usta? IdIleGetir(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT u.id, u.ad_soyad, u.uzmanlik_alani, u.telefon, u.aktif, u.olusturma_tarihi,
       COUNT(sk.id) AS aktif_arac_sayisi,
       COALESCE(SUM(sk.tahmini_tamir_suresi_saat), 0) AS toplam_tahmini_saat
FROM ustalar u
LEFT JOIN servis_kayitlari sk ON sk.usta_id = u.id AND sk.durum = 3
WHERE u.id = @Id
GROUP BY u.id, u.ad_soyad, u.uzmanlik_alani, u.telefon, u.aktif, u.olusturma_tarihi;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using MySqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? UstaOku(reader) : null;
    }

    public Usta? AdSoyadIleGetir(string adSoyad)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT u.id, u.ad_soyad, u.uzmanlik_alani, u.telefon, u.aktif, u.olusturma_tarihi,
       COUNT(sk.id) AS aktif_arac_sayisi,
       COALESCE(SUM(sk.tahmini_tamir_suresi_saat), 0) AS toplam_tahmini_saat
FROM ustalar u
LEFT JOIN servis_kayitlari sk ON sk.usta_id = u.id AND sk.durum = 3
WHERE u.ad_soyad = @AdSoyad
GROUP BY u.id, u.ad_soyad, u.uzmanlik_alani, u.telefon, u.aktif, u.olusturma_tarihi;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@AdSoyad", adSoyad.Trim());

        using MySqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? UstaOku(reader) : null;
    }

    public int Ekle(Usta usta)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
INSERT INTO ustalar (ad_soyad, uzmanlik_alani, telefon, aktif, olusturma_tarihi)
VALUES (@AdSoyad, @UzmanlikAlani, @Telefon, @Aktif, @OlusturmaTarihi);
SELECT LAST_INSERT_ID();";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@AdSoyad", usta.AdSoyad);
        command.Parameters.AddWithValue("@UzmanlikAlani", usta.UzmanlikAlani);
        command.Parameters.AddWithValue("@Telefon", usta.Telefon);
        command.Parameters.AddWithValue("@Aktif", usta.Aktif ? 1 : 0);
        command.Parameters.AddWithValue("@OlusturmaTarihi", usta.OlusturmaTarihi);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Guncelle(Usta usta)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
UPDATE ustalar
SET ad_soyad = @AdSoyad,
    uzmanlik_alani = @UzmanlikAlani,
    telefon = @Telefon,
    aktif = @Aktif
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", usta.Id);
        command.Parameters.AddWithValue("@AdSoyad", usta.AdSoyad);
        command.Parameters.AddWithValue("@UzmanlikAlani", usta.UzmanlikAlani);
        command.Parameters.AddWithValue("@Telefon", usta.Telefon);
        command.Parameters.AddWithValue("@Aktif", usta.Aktif ? 1 : 0);
        command.ExecuteNonQuery();
    }

    public void PasifeAl(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE ustalar SET aktif = 0 WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void AktifEt(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE ustalar SET aktif = 1 WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static Usta UstaOku(MySqlDataReader reader)
    {
        return Usta.VeritabanindanOlustur(
            reader.GetInt32("id"),
            reader.GetString("ad_soyad"),
            reader.GetString("uzmanlik_alani"),
            reader.GetString("telefon"),
            reader.GetBoolean("aktif"),
            reader.GetDateTime("olusturma_tarihi"),
            Convert.ToInt32(reader.GetValue(reader.GetOrdinal("aktif_arac_sayisi"))),
            Convert.ToInt32(reader.GetValue(reader.GetOrdinal("toplam_tahmini_saat"))));
    }
}
