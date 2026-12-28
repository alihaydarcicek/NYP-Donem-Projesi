namespace OncuOtoServis.Entities.Models;

public class Usta
{
    public int Id { get; private set; }
    public string AdSoyad { get; private set; } = string.Empty;
    public string UzmanlikAlani { get; private set; } = string.Empty;
    public string Telefon { get; private set; } = string.Empty;
    public bool Aktif { get; private set; } = true;
    public DateTime OlusturmaTarihi { get; private set; } = DateTime.Now;
    public int AktifAracSayisi { get; private set; }
    public int ToplamTahminiSaat { get; private set; }

    public string GorunenAd => $"{AdSoyad} ({UzmanlikAlani}) - Aktif: {AktifAracSayisi}/3 araç ({ToplamTahminiSaat} saat)";

    private Usta()
    {
    }

    public Usta(string adSoyad, string uzmanlikAlani, string telefon)
    {
        BilgileriGuncelle(adSoyad, uzmanlikAlani, telefon);
        Aktif = true;
        OlusturmaTarihi = DateTime.Now;
    }

    public static Usta VeritabanindanOlustur(
        int id,
        string adSoyad,
        string uzmanlikAlani,
        string telefon,
        bool aktif,
        DateTime olusturmaTarihi,
        int aktifAracSayisi = 0,
        int toplamTahminiSaat = 0)
    {
        return new Usta
        {
            Id = id,
            AdSoyad = adSoyad,
            UzmanlikAlani = uzmanlikAlani,
            Telefon = telefon,
            Aktif = aktif,
            OlusturmaTarihi = olusturmaTarihi,
            AktifAracSayisi = aktifAracSayisi,
            ToplamTahminiSaat = toplamTahminiSaat
        };
    }

    public void BilgileriGuncelle(string adSoyad, string uzmanlikAlani, string telefon)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
        {
            throw new ArgumentException("Usta adı soyadı boş olamaz.", nameof(adSoyad));
        }

        if (string.IsNullOrWhiteSpace(uzmanlikAlani))
        {
            throw new ArgumentException("Uzmanlık alanı boş olamaz.", nameof(uzmanlikAlani));
        }

        AdSoyad = adSoyad.Trim();
        UzmanlikAlani = uzmanlikAlani.Trim();
        Telefon = telefon != null ? telefon.Trim() : string.Empty;
    }

    public void IsYukuAyarla(int aktifAracSayisi, int toplamTahminiSaat)
    {
        if (aktifAracSayisi < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aktifAracSayisi), "Aktif araç sayısı negatif olamaz.");
        }

        if (toplamTahminiSaat < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(toplamTahminiSaat), "Toplam tahmini saat negatif olamaz.");
        }

        AktifAracSayisi = aktifAracSayisi;
        ToplamTahminiSaat = toplamTahminiSaat;
    }

    public void PasifeAl() => Aktif = false;

    public void AktifEt() => Aktif = true;

    public override string ToString() => GorunenAd;
}
