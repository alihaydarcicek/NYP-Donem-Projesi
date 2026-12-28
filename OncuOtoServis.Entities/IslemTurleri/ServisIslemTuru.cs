using OncuOtoServis.Entities.Enums;

namespace OncuOtoServis.Entities.IslemTurleri;

public abstract class ServisIslemTuru
{
    public abstract IslemTuruKodu Kod { get; }
    public abstract string Ad { get; }
    public abstract int TemelTamirSuresiSaat { get; }
    public abstract decimal SaatlikIscilikUcreti { get; }
    public abstract decimal ParcaBasinaEkSaat { get; }
    public virtual string OzelKuralAciklamasi => string.Empty;

    public virtual int TahminiSureHesapla(int toplamParcaAdedi)
    {
        if (toplamParcaAdedi < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(toplamParcaAdedi), "Toplam parça adedi negatif olamaz.");
        }

        int ekSaat = (int)Math.Ceiling(toplamParcaAdedi * ParcaBasinaEkSaat);
        return TemelTamirSuresiSaat + ekSaat;
    }

    public virtual decimal IscilikUcretiHesapla(int toplamParcaAdedi)
    {
        return TahminiSureHesapla(toplamParcaAdedi) * SaatlikIscilikUcreti;
    }

    public decimal ToplamFiyatHesapla(decimal parcaToplami, int toplamParcaAdedi)
    {
        if (parcaToplami < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parcaToplami), "Parça toplamı negatif olamaz.");
        }

        return parcaToplami + IscilikUcretiHesapla(toplamParcaAdedi);
    }

    public override string ToString() => Ad;
}
