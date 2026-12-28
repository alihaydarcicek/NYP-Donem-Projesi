namespace OncuOtoServis.Entities.Models;

public class Parca
{
    public int Id { get; private set; }
    public string ParcaKodu { get; private set; } = string.Empty;
    public string ParcaAdi { get; private set; } = string.Empty;
    public decimal BirimFiyat { get; private set; }
    public int StokAdedi { get; private set; }
    public bool Aktif { get; private set; } = true;
    public DateTime OlusturmaTarihi { get; private set; } = DateTime.Now;

    public string GorunenAd => $"{ParcaKodu} - {ParcaAdi} (Stok: {StokAdedi} | {BirimFiyat:N2} TL)";

    private Parca()
    {
    }

    public Parca(string parcaKodu, string parcaAdi, decimal birimFiyat, int stokAdedi)
    {
        if (stokAdedi < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stokAdedi), "Başlangıç stok adedi negatif olamaz.");
        }

        BilgileriGuncelle(parcaKodu, parcaAdi, birimFiyat);
        StokAdedi = stokAdedi;
        Aktif = true;
        OlusturmaTarihi = DateTime.Now;
    }

    public static Parca VeritabanindanOlustur(
        int id,
        string parcaKodu,
        string parcaAdi,
        decimal birimFiyat,
        int stokAdedi,
        bool aktif,
        DateTime olusturmaTarihi)
    {
        return new Parca
        {
            Id = id,
            ParcaKodu = parcaKodu,
            ParcaAdi = parcaAdi,
            BirimFiyat = birimFiyat,
            StokAdedi = stokAdedi,
            Aktif = aktif,
            OlusturmaTarihi = olusturmaTarihi
        };
    }

    public void BilgileriGuncelle(string parcaKodu, string parcaAdi, decimal birimFiyat)
    {
        if (string.IsNullOrWhiteSpace(parcaKodu))
        {
            throw new ArgumentException("Parça kodu boş olamaz.", nameof(parcaKodu));
        }

        if (string.IsNullOrWhiteSpace(parcaAdi))
        {
            throw new ArgumentException("Parça adı boş olamaz.", nameof(parcaAdi));
        }

        if (birimFiyat < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(birimFiyat), "Birim fiyat negatif olamaz.");
        }

        ParcaKodu = parcaKodu.Trim().ToUpperInvariant();
        ParcaAdi = parcaAdi.Trim();
        BirimFiyat = decimal.Round(birimFiyat, 2);
    }

    public void StokDus(int adet)
    {
        if (adet <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(adet), "Düşülecek adet sıfırdan büyük olmalıdır.");
        }

        if (adet > StokAdedi)
        {
            throw new InvalidOperationException($"Yetersiz stok! Mevcut: {StokAdedi}, İstenen: {adet}");
        }

        StokAdedi -= adet;
    }

    public void StokEkle(int adet)
    {
        if (adet <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(adet), "Eklenecek adet sıfırdan büyük olmalıdır.");
        }

        StokAdedi += adet;
    }

    public void PasifeAl() => Aktif = false;

    public void AktifEt() => Aktif = true;

    public override string ToString() => GorunenAd;
}
