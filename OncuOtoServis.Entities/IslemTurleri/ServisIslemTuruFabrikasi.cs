using OncuOtoServis.Entities.Enums;

namespace OncuOtoServis.Entities.IslemTurleri;

public static class ServisIslemTuruFabrikasi
{
    public static ServisIslemTuru Olustur(IslemTuruKodu kod)
    {
        switch (kod)
        {
            case IslemTuruKodu.PeriyodikBakim:
                return new PeriyodikBakimIslem();
            case IslemTuruKodu.MekanikAriza:
                return new MekanikArizaIslem();
            case IslemTuruKodu.AgirMotorOnarim:
                return new AgirMotorOnarimIslem();
            default:
                throw new ArgumentOutOfRangeException(nameof(kod), $"Tanımsız işlem türü kodu: {kod}");
        }
    }

    public static IReadOnlyList<ServisIslemTuru> TumunuGetir()
    {
        return new List<ServisIslemTuru>
        {
            new PeriyodikBakimIslem(),
            new MekanikArizaIslem(),
            new AgirMotorOnarimIslem()
        };
    }
}
