using OncuOtoServis.BLL;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        ServiceContainer servisler = new ServiceContainer();
        BaglantiSonucu baglantiSonucu = servisler.VeritabaniBaglantisiniTestEt();

        if (!baglantiSonucu.Basarili)
        {
            MessageBox.Show(
                baglantiSonucu.Mesaj + "\n\nKurulum adımları:\n1. OncuOtoServis.UI/appsettings.example.json dosyasını appsettings.json olarak kopyalayıp MySQL bilgilerinizi giriniz.\n2. database/schema.sql ve database/seed.sql dosyalarını MySQL üzerinde çalıştırınız.",
                "Veri Tabanı Bağlantı Uyarısı - Öncü Oto Servis",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        Application.Run(new AnaForm(servisler, baglantiSonucu.Basarili));
    }
}
