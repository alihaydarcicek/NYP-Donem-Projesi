using OncuOtoServis.Entities.Enums;

namespace OncuOtoServis.Entities.IslemTurleri;

public sealed class PeriyodikBakimIslem : ServisIslemTuru
{
    public override IslemTuruKodu Kod => IslemTuruKodu.PeriyodikBakim;
    public override string Ad => "Periyodik Bakım";
    public override int TemelTamirSuresiSaat => 2;
    public override decimal SaatlikIscilikUcreti => 600m;
    public override decimal ParcaBasinaEkSaat => 0.25m;
    public override string OzelKuralAciklamasi => "4+ parça değişiminde %10 işçilik indirimi uygulanır.";

    public override decimal IscilikUcretiHesapla(int toplamParcaAdedi)
    {
        decimal temelIscilik = base.IscilikUcretiHesapla(toplamParcaAdedi);
        if (toplamParcaAdedi >= 4)
        {
            return decimal.Round(temelIscilik * 0.90m, 2); // 4 ve üzeri parçalı kapsamlı periyodik bakımda %10 işçilik indirimi
        }

        return temelIscilik;
    }
}
