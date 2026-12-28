using OncuOtoServis.Entities.Enums;

namespace OncuOtoServis.Entities.IslemTurleri;

public sealed class AgirMotorOnarimIslem : ServisIslemTuru
{
    public override IslemTuruKodu Kod => IslemTuruKodu.AgirMotorOnarim;
    public override string Ad => "Ağır Motor Onarımı";
    public override int TemelTamirSuresiSaat => 12;
    public override decimal SaatlikIscilikUcreti => 1200m;
    public override decimal ParcaBasinaEkSaat => 1.00m;
    public override string OzelKuralAciklamasi => "3+ parça değişiminde +2 saat motor test/kalibrasyon eklenir.";

    public override int TahminiSureHesapla(int toplamParcaAdedi)
    {
        int temelSure = base.TahminiSureHesapla(toplamParcaAdedi);
        if (toplamParcaAdedi >= 3)
        {
            return temelSure + 2; // 3 ve üzeri parça değişiminde +2 saat motor test ve kalibrasyon süresi
        }

        return temelSure;
    }
}
