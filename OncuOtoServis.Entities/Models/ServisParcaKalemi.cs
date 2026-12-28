namespace OncuOtoServis.Entities.Models;

public class ServisParcaKalemi
{
    public int Id { get; private set; }
    public int ServisKaydiId { get; private set; }
    public int ParcaId { get; private set; }
    public string ParcaKodu { get; private set; } = string.Empty;
    public string ParcaAdi { get; private set; } = string.Empty;
    public int Adet { get; private set; }
    public decimal BirimFiyat { get; private set; }
    public decimal ToplamTutar => Adet * BirimFiyat;
    public DateTime EklenmeTarihi { get; private set; } = DateTime.Now;

    private ServisParcaKalemi()
    {
    }

    public ServisParcaKalemi(int servisKaydiId, int parcaId, string parcaKodu, string parcaAdi, int adet, decimal birimFiyat)
    {
        if (servisKaydiId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(servisKaydiId), "Geçersiz servis kaydı.");
        }

        if (parcaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parcaId), "Geçersiz parça.");
        }

        if (adet <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(adet), "Adet sıfırdan büyük olmalıdır.");
        }

        if (birimFiyat < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(birimFiyat), "Birim fiyat negatif olamaz.");
        }

        ServisKaydiId = servisKaydiId;
        ParcaId = parcaId;
        ParcaKodu = parcaKodu;
        ParcaAdi = parcaAdi;
        Adet = adet;
        BirimFiyat = decimal.Round(birimFiyat, 2);
        EklenmeTarihi = DateTime.Now;
    }

    public static ServisParcaKalemi VeritabanindanOlustur(
        int id,
        int servisKaydiId,
        int parcaId,
        string parcaKodu,
        string parcaAdi,
        int adet,
        decimal birimFiyat,
        DateTime eklenmeTarihi)
    {
        return new ServisParcaKalemi
        {
            Id = id,
            ServisKaydiId = servisKaydiId,
            ParcaId = parcaId,
            ParcaKodu = parcaKodu,
            ParcaAdi = parcaAdi,
            Adet = adet,
            BirimFiyat = birimFiyat,
            EklenmeTarihi = eklenmeTarihi
        };
    }
}
