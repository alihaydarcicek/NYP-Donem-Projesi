using OncuOtoServis.Entities.Enums;

namespace OncuOtoServis.Entities.IslemTurleri;

public sealed class MekanikArizaIslem : ServisIslemTuru
{
    public override IslemTuruKodu Kod => IslemTuruKodu.MekanikAriza;
    public override string Ad => "Mekanik Arıza";
    public override int TemelTamirSuresiSaat => 5;
    public override decimal SaatlikIscilikUcreti => 850m;
    public override decimal ParcaBasinaEkSaat => 0.50m;
}
