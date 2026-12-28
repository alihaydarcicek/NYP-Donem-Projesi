namespace OncuOtoServis.Entities.Models;

public class Arac
{
    public int Id { get; private set; }
    public string Plaka { get; private set; } = string.Empty;
    public string Marka { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public int ModelYili { get; private set; }
    public string MusteriAdi { get; private set; } = string.Empty;
    public string MusteriTelefon { get; private set; } = string.Empty;
    public int SonBakimKm { get; private set; }
    public int GuncelKm { get; private set; }
    public int BakimPeriyoduKm { get; private set; } = 10000;
    public bool Aktif { get; private set; } = true;
    public DateTime OlusturmaTarihi { get; private set; } = DateTime.Now;

    public string GorunenAd => $"{Plaka} - {Marka} {Model} ({MusteriAdi})";

    private Arac()
    {
    }

    public Arac(
        string plaka,
        string marka,
        string model,
        int modelYili,
        string musteriAdi,
        string musteriTelefon,
        int sonBakimKm,
        int guncelKm,
        int bakimPeriyoduKm = 10000)
    {
        BilgileriGuncelle(plaka, marka, model, modelYili, musteriAdi, musteriTelefon, sonBakimKm, guncelKm, bakimPeriyoduKm);
        Aktif = true;
        OlusturmaTarihi = DateTime.Now;
    }

    public static Arac VeritabanindanOlustur(
        int id,
        string plaka,
        string marka,
        string model,
        int modelYili,
        string musteriAdi,
        string musteriTelefon,
        int sonBakimKm,
        int guncelKm,
        int bakimPeriyoduKm,
        bool aktif,
        DateTime olusturmaTarihi)
    {
        return new Arac
        {
            Id = id,
            Plaka = plaka,
            Marka = marka,
            Model = model,
            ModelYili = modelYili,
            MusteriAdi = musteriAdi,
            MusteriTelefon = musteriTelefon,
            SonBakimKm = sonBakimKm,
            GuncelKm = guncelKm,
            BakimPeriyoduKm = bakimPeriyoduKm,
            Aktif = aktif,
            OlusturmaTarihi = olusturmaTarihi
        };
    }

    public void BilgileriGuncelle(
        string plaka,
        string marka,
        string model,
        int modelYili,
        string musteriAdi,
        string musteriTelefon,
        int sonBakimKm,
        int guncelKm,
        int bakimPeriyoduKm)
    {
        if (string.IsNullOrWhiteSpace(plaka))
        {
            throw new ArgumentException("Plaka boş olamaz.", nameof(plaka));
        }

        if (string.IsNullOrWhiteSpace(marka))
        {
            throw new ArgumentException("Marka boş olamaz.", nameof(marka));
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ArgumentException("Model boş olamaz.", nameof(model));
        }

        int enBuyukYil = DateTime.Now.Year + 1;
        if (modelYili < 1950 || modelYili > enBuyukYil)
        {
            throw new ArgumentOutOfRangeException(nameof(modelYili), $"Model yılı 1950 ile {enBuyukYil} arasında olmalıdır.");
        }

        if (string.IsNullOrWhiteSpace(musteriAdi))
        {
            throw new ArgumentException("Müşteri adı boş olamaz.", nameof(musteriAdi));
        }

        if (sonBakimKm < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sonBakimKm), "Son bakım kilometresi negatif olamaz.");
        }

        if (guncelKm < sonBakimKm)
        {
            throw new ArgumentOutOfRangeException(nameof(guncelKm), "Güncel kilometre son bakım kilometresinden küçük olamaz.");
        }

        if (bakimPeriyoduKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bakimPeriyoduKm), "Bakım periyodu sıfırdan büyük olmalıdır.");
        }

        Plaka = PlakaNormalizeEt(plaka);
        Marka = marka.Trim();
        Model = model.Trim();
        ModelYili = modelYili;
        MusteriAdi = musteriAdi.Trim();
        MusteriTelefon = musteriTelefon != null ? musteriTelefon.Trim() : string.Empty;
        SonBakimKm = sonBakimKm;
        GuncelKm = guncelKm;
        BakimPeriyoduKm = bakimPeriyoduKm;
    }

    public void KmGuncelle(int yeniGuncelKm, bool periyodikBakimTamamlandi)
    {
        if (yeniGuncelKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(yeniGuncelKm), "Güncel kilometre sıfırdan büyük olmalıdır.");
        }

        if (yeniGuncelKm < SonBakimKm)
        {
            throw new InvalidOperationException($"Güncel kilometre ({yeniGuncelKm:N0} km) son bakım kilometresinden ({SonBakimKm:N0} km) küçük olamaz.");
        }

        GuncelKm = yeniGuncelKm;
        if (periyodikBakimTamamlandi)
        {
            SonBakimKm = yeniGuncelKm;
        }
    }

    public int PeriyodikBakimaKalanKm(int girisKm)
    {
        int fark = girisKm - SonBakimKm;
        return Math.Max(0, BakimPeriyoduKm - fark);
    }

    public void PasifeAl() => Aktif = false;

    public void AktifEt() => Aktif = true;

    public static string PlakaNormalizeEt(string plaka)
    {
        return string.Join(" ", plaka.Trim().Replace('ı', 'I').Replace('İ', 'I').ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public override string ToString() => GorunenAd;
}
