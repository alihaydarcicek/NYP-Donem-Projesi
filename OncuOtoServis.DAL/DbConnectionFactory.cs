using System.Text.Json;
using MySqlConnector;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.DAL;

public sealed class DbConnectionFactory
{
    private readonly string? _connectionString;
    private readonly string? _yapilandirmaHatasi;

    public bool YapilandirmaGecerli => !string.IsNullOrWhiteSpace(_connectionString);

    public DbConnectionFactory(string? connectionString = null)
    {
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            _connectionString = connectionString;
            return;
        }

        string? configPath = CozumleAppSettingsYolu();
        if (configPath == null)
        {
            _yapilandirmaHatasi = "appsettings.json dosyası bulunamadı. Lütfen OncuOtoServis.UI/appsettings.example.json dosyasını appsettings.json olarak kopyalayıp MySQL bilgilerinizi giriniz.";
            return;
        }

        try
        {
            string json = File.ReadAllText(configPath);
            using JsonDocument doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connSection) &&
                connSection.TryGetProperty("MySqlConnection", out JsonElement mysqlProp))
            {
                string? okunan = mysqlProp.GetString();
                if (!string.IsNullOrWhiteSpace(okunan))
                {
                    _connectionString = okunan;
                    return;
                }
            }

            _yapilandirmaHatasi = "appsettings.json içinde ConnectionStrings:MySqlConnection ayarı eksik veya boş.";
        }
        catch (Exception ex)
        {
            _yapilandirmaHatasi = $"appsettings.json dosyası okunamadı: {ex.Message}";
        }
    }

    public MySqlConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            string hata = _yapilandirmaHatasi != null ? _yapilandirmaHatasi : "MySQL bağlantı dizesi tanımlı değil.";
            throw new InvalidOperationException(hata);
        }

        return new MySqlConnection(_connectionString);
    }

    public BaglantiSonucu BaglantiyiTestEt()
    {
        if (!YapilandirmaGecerli)
        {
            string hata = _yapilandirmaHatasi != null ? _yapilandirmaHatasi : "appsettings.json içinde geçerli bir MySQL bağlantı dizesi bulunamadı.";
            return new BaglantiSonucu(false, hata);
        }

        try
        {
            using MySqlConnection connection = CreateConnection();
            connection.Open();
            using MySqlCommand command = new MySqlCommand("SELECT 1 FROM ustalar LIMIT 1;", connection);
            command.ExecuteScalar();
            return new BaglantiSonucu(true, "MySQL veri tabanı bağlantısı başarılı.");
        }
        catch (MySqlException ex)
        {
            if (ex.Number == 1146)
            {
                return new BaglantiSonucu(false, "Veri tabanına bağlanıldı ancak tablolar bulunamadı. Lütfen önce database/schema.sql ve database/seed.sql dosyalarını MySQL üzerinde çalıştırınız.");
            }
            else if (ex.Number == 1049)
            {
                return new BaglantiSonucu(false, "Hedef veri tabanı bulunamadı. Lütfen appsettings.json içindeki Database adını ve database/schema.sql kurulumunu kontrol ediniz.");
            }

            return new BaglantiSonucu(false, $"MySQL bağlantısı kurulamadı ({ex.Number}): {ex.Message}\n\nLütfen appsettings.json bağlantı bilgilerinizi ve fakülte dışındaysanız Check Point VPN (vpn.uludag.edu.tr) bağlantısının açık olduğunu kontrol ediniz.");
        }
        catch (Exception ex)
        {
            return new BaglantiSonucu(false, $"Veri tabanı bağlantı testi başarısız: {ex.Message}");
        }
    }

    private static string? CozumleAppSettingsYolu()
    {
        string baseYol = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (File.Exists(baseYol))
        {
            return baseYol;
        }

        string currentYol = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        if (File.Exists(currentYol))
        {
            return currentYol;
        }

        return null;
    }
}
