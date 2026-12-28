using MySqlConnector;
using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.DAL.Repositories;

public sealed class ParcaRepository : IParcaRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ParcaRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public List<Parca> Listele(string? arama = null, bool sadeceKritikStok = false, int kritikEsik = 5, bool sadeceAktif = true)
    {
        List<Parca> parcalar = new List<Parca>();
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT id, parca_kodu, parca_adi, birim_fiyat, stok_adedi, aktif, olusturma_tarihi
FROM parcalar
WHERE (@SadeceAktif = 0 OR aktif = 1)
  AND (@SadeceKritik = 0 OR stok_adedi <= @KritikEsik)
  AND (@Arama IS NULL OR parca_adi LIKE @AramaLike OR parca_kodu LIKE @AramaLike)
ORDER BY parca_adi ASC;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        string? temizArama = string.IsNullOrWhiteSpace(arama) ? null : arama.Trim();
        command.Parameters.AddWithValue("@SadeceAktif", sadeceAktif ? 1 : 0);
        command.Parameters.AddWithValue("@SadeceKritik", sadeceKritikStok ? 1 : 0);
        command.Parameters.AddWithValue("@KritikEsik", kritikEsik);
        command.Parameters.AddWithValue("@Arama", temizArama != null ? (object)temizArama : DBNull.Value);
        command.Parameters.AddWithValue("@AramaLike", temizArama == null ? DBNull.Value : $"%{temizArama}%");

        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            parcalar.Add(ParcaOku(reader));
        }

        return parcalar;
    }

    public Parca? IdIleGetir(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT id, parca_kodu, parca_adi, birim_fiyat, stok_adedi, aktif, olusturma_tarihi
FROM parcalar
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using MySqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ParcaOku(reader) : null;
    }

    public Parca? KodIleGetir(string parcaKodu)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
SELECT id, parca_kodu, parca_adi, birim_fiyat, stok_adedi, aktif, olusturma_tarihi
FROM parcalar
WHERE parca_kodu = @ParcaKodu;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ParcaKodu", parcaKodu.Trim().ToUpperInvariant());

        using MySqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ParcaOku(reader) : null;
    }

    public int Ekle(Parca parca)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
INSERT INTO parcalar (parca_kodu, parca_adi, birim_fiyat, stok_adedi, aktif, olusturma_tarihi)
VALUES (@ParcaKodu, @ParcaAdi, @BirimFiyat, @StokAdedi, @Aktif, @OlusturmaTarihi);
SELECT LAST_INSERT_ID();";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ParcaKodu", parca.ParcaKodu);
        command.Parameters.AddWithValue("@ParcaAdi", parca.ParcaAdi);
        command.Parameters.AddWithValue("@BirimFiyat", parca.BirimFiyat);
        command.Parameters.AddWithValue("@StokAdedi", parca.StokAdedi);
        command.Parameters.AddWithValue("@Aktif", parca.Aktif ? 1 : 0);
        command.Parameters.AddWithValue("@OlusturmaTarihi", parca.OlusturmaTarihi);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Guncelle(Parca parca)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = @"
UPDATE parcalar
SET parca_kodu = @ParcaKodu,
    parca_adi = @ParcaAdi,
    birim_fiyat = @BirimFiyat,
    aktif = @Aktif
WHERE id = @Id;";

        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", parca.Id);
        command.Parameters.AddWithValue("@ParcaKodu", parca.ParcaKodu);
        command.Parameters.AddWithValue("@ParcaAdi", parca.ParcaAdi);
        command.Parameters.AddWithValue("@BirimFiyat", parca.BirimFiyat);
        command.Parameters.AddWithValue("@Aktif", parca.Aktif ? 1 : 0);
        command.ExecuteNonQuery();
    }

    public void StokGuncelle(int parcaId, int yeniStokAdedi)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE parcalar SET stok_adedi = @StokAdedi WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", parcaId);
        command.Parameters.AddWithValue("@StokAdedi", yeniStokAdedi);
        command.ExecuteNonQuery();
    }

    public void PasifeAl(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE parcalar SET aktif = 0 WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void AktifEt(int id)
    {
        using MySqlConnection connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string sql = "UPDATE parcalar SET aktif = 1 WHERE id = @Id;";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static Parca ParcaOku(MySqlDataReader reader)
    {
        return Parca.VeritabanindanOlustur(
            reader.GetInt32("id"),
            reader.GetString("parca_kodu"),
            reader.GetString("parca_adi"),
            reader.GetDecimal("birim_fiyat"),
            reader.GetInt32("stok_adedi"),
            reader.GetBoolean("aktif"),
            reader.GetDateTime("olusturma_tarihi"));
    }
}
