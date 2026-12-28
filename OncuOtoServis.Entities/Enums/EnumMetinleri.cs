namespace OncuOtoServis.Entities.Enums;

public static class EnumMetinleri
{
    public static string DurumAdi(ServisDurumu durum)
    {
        switch (durum)
        {
            case ServisDurumu.KabulEdildi:
                return "Kabul Edildi";
            case ServisDurumu.Reddedildi:
                return "Reddedildi";
            case ServisDurumu.Islemde:
                return "İşlemde";
            case ServisDurumu.Tamamlandi:
                return "Tamamlandı";
            case ServisDurumu.TeslimEdildi:
                return "Teslim Edildi";
            default:
                return durum.ToString();
        }
    }

    public static string IslemTuruAdi(IslemTuruKodu kod)
    {
        switch (kod)
        {
            case IslemTuruKodu.PeriyodikBakim:
                return "Periyodik Bakım";
            case IslemTuruKodu.MekanikAriza:
                return "Mekanik Arıza";
            case IslemTuruKodu.AgirMotorOnarim:
                return "Ağır Motor Onarımı";
            default:
                return kod.ToString();
        }
    }
}
