using OncuOtoServis.Entities.Enums;

namespace OncuOtoServis.Entities.Models;

public class ServisKaydi
{
    private readonly List<ServisParcaKalemi> _parcaKalemleri = new List<ServisParcaKalemi>();

    public int Id { get; private set; }
    public int AracId { get; private set; }
    public int? UstaId { get; private set; }
    public IslemTuruKodu IslemTuru { get; private set; }
    public int GirisKm { get; private set; }
    public ServisDurumu Durum { get; private set; }
    public string SikayetAciklama { get; private set; } = string.Empty;
    public string ServisNotu { get; private set; } = string.Empty;
    public string RedNedeni { get; private set; } = string.Empty;
    public int TahminiTamirSuresiSaat { get; private set; }
    public DateTime? TahminiBitisTarihi { get; private set; }
    public decimal IscilikUcreti { get; private set; }
    public decimal ParcaToplami { get; private set; }
    public decimal GenelToplam { get; private set; }
    public DateTime GirisTarihi { get; private set; } = DateTime.Now;
    public DateTime? TamamlanmaTarihi { get; private set; }
    public DateTime? TeslimTarihi { get; private set; }

    public string AracPlaka { get; private set; } = string.Empty;
    public string AracBilgi { get; private set; } = string.Empty;
    public string MusteriAdi { get; private set; } = string.Empty;
    public string UstaAdi { get; private set; } = string.Empty;

    public IReadOnlyList<ServisParcaKalemi> ParcaKalemleri => _parcaKalemleri.AsReadOnly();

    public string DurumAdi => EnumMetinleri.DurumAdi(Durum);
    public string IslemTuruAdi => EnumMetinleri.IslemTuruAdi(IslemTuru);

    public ServisKaydi()
    {
    }

    public static ServisKaydi VeritabanindanOlustur(
        int id,
        int aracId,
        int? ustaId,
        IslemTuruKodu islemTuru,
        int girisKm,
        ServisDurumu durum,
        string sikayetAciklama,
        string servisNotu,
        string redNedeni,
        int tahminiTamirSuresiSaat,
        DateTime? tahminiBitisTarihi,
        decimal iscilikUcreti,
        decimal parcaToplami,
        decimal genelToplam,
        DateTime girisTarihi,
        DateTime? tamamlanmaTarihi,
        DateTime? teslimTarihi,
        string aracPlaka,
        string aracBilgi,
        string musteriAdi,
        string ustaAdi)
    {
        return new ServisKaydi
        {
            Id = id,
            AracId = aracId,
            UstaId = ustaId,
            IslemTuru = islemTuru,
            GirisKm = girisKm,
            Durum = durum,
            SikayetAciklama = sikayetAciklama,
            ServisNotu = servisNotu,
            RedNedeni = redNedeni,
            TahminiTamirSuresiSaat = tahminiTamirSuresiSaat,
            TahminiBitisTarihi = tahminiBitisTarihi,
            IscilikUcreti = iscilikUcreti,
            ParcaToplami = parcaToplami,
            GenelToplam = genelToplam,
            GirisTarihi = girisTarihi,
            TamamlanmaTarihi = tamamlanmaTarihi,
            TeslimTarihi = teslimTarihi,
            AracPlaka = aracPlaka,
            AracBilgi = aracBilgi,
            MusteriAdi = musteriAdi,
            UstaAdi = ustaAdi
        };
    }

    public void KabulEt(int aracId, IslemTuruKodu islemTuru, int girisKm, string sikayetAciklama, int tahminiSaat, decimal iscilikUcreti)
    {
        if (aracId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aracId), "Geçersiz araç.");
        }

        if (girisKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(girisKm), "Giriş kilometresi sıfırdan büyük olmalıdır.");
        }

        if (tahminiSaat < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tahminiSaat), "Tahmini tamir süresi negatif olamaz.");
        }

        if (iscilikUcreti < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iscilikUcreti), "İşçilik ücreti negatif olamaz.");
        }

        AracId = aracId;
        IslemTuru = islemTuru;
        GirisKm = girisKm;
        SikayetAciklama = sikayetAciklama != null ? sikayetAciklama.Trim() : string.Empty;
        Durum = ServisDurumu.KabulEdildi;
        RedNedeni = string.Empty;
        TahminiTamirSuresiSaat = tahminiSaat;
        TahminiBitisTarihi = null;
        IscilikUcreti = decimal.Round(iscilikUcreti, 2);
        ParcaToplami = 0m;
        GenelToplam = IscilikUcreti;
        GirisTarihi = DateTime.Now;
    }

    public void Reddet(int aracId, IslemTuruKodu islemTuru, int girisKm, string sikayetAciklama, string neden)
    {
        if (aracId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aracId), "Geçersiz araç.");
        }

        if (girisKm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(girisKm), "Giriş kilometresi sıfırdan büyük olmalıdır.");
        }

        AracId = aracId;
        IslemTuru = islemTuru;
        GirisKm = girisKm;
        SikayetAciklama = sikayetAciklama != null ? sikayetAciklama.Trim() : string.Empty;
        GirisTarihi = DateTime.Now;
        Reddet(neden);
    }

    public void Reddet(string neden)
    {
        if (string.IsNullOrWhiteSpace(neden))
        {
            throw new ArgumentException("Red nedeni boş olamaz.", nameof(neden));
        }

        if (Durum == ServisDurumu.Islemde || Durum == ServisDurumu.Tamamlandi || Durum == ServisDurumu.TeslimEdildi)
        {
            throw new InvalidOperationException("İşlemdeki, tamamlanan veya teslim edilen bir servis kaydı reddedilemez.");
        }

        Durum = ServisDurumu.Reddedildi;
        RedNedeni = neden.Trim();
        UstaId = null;
        TahminiTamirSuresiSaat = 0;
        TahminiBitisTarihi = null;
        IscilikUcreti = 0m;
        ParcaToplami = 0m;
        GenelToplam = 0m;
    }

    public void UstayaAta(int ustaId, int tahminiSaat, decimal iscilikUcreti)
    {
        if (Durum != ServisDurumu.KabulEdildi)
        {
            throw new InvalidOperationException($"Yalnızca 'Kabul Edildi' durumundaki kayda usta atanabilir. Mevcut durum: {DurumAdi}");
        }

        if (ustaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ustaId), "Geçersiz usta seçimi.");
        }

        if (tahminiSaat <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tahminiSaat), "Tahmini tamir süresi sıfırdan büyük olmalıdır.");
        }

        if (iscilikUcreti < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iscilikUcreti), "İşçilik ücreti negatif olamaz.");
        }

        UstaId = ustaId;
        TahminiTamirSuresiSaat = tahminiSaat;
        TahminiBitisTarihi = DateTime.Now.AddHours(tahminiSaat);
        IscilikUcreti = decimal.Round(iscilikUcreti, 2);
        GenelToplam = decimal.Round(ParcaToplami + IscilikUcreti, 2);
    }

    public void IslemeAl()
    {
        if (Durum != ServisDurumu.KabulEdildi)
        {
            throw new InvalidOperationException($"Yalnızca 'Kabul Edildi' durumundaki kayıt işleme alınabilir. Mevcut durum: {DurumAdi}");
        }

        if (!UstaId.HasValue)
        {
            throw new InvalidOperationException("İşleme almadan önce bir usta atanmalıdır.");
        }

        Durum = ServisDurumu.Islemde;
    }

    public void MaliyetVeSureGuncelle(int tahminiSaat, decimal iscilikUcreti, decimal parcaToplami)
    {
        if (Durum != ServisDurumu.KabulEdildi && Durum != ServisDurumu.Islemde)
        {
            throw new InvalidOperationException($"Bu durumdaki ({DurumAdi}) servis kaydının parça ve maliyet bilgileri güncellenemez.");
        }

        if (tahminiSaat < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tahminiSaat), "Tahmini süre negatif olamaz.");
        }

        if (iscilikUcreti < 0 || parcaToplami < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iscilikUcreti), "Ücret alanları negatif olamaz.");
        }

        int farkSaat = tahminiSaat - TahminiTamirSuresiSaat;
        TahminiTamirSuresiSaat = tahminiSaat;
        if (Durum == ServisDurumu.Islemde)
        {
            if (TahminiBitisTarihi.HasValue)
            {
                TahminiBitisTarihi = TahminiBitisTarihi.Value.AddHours(farkSaat);
                if (TahminiBitisTarihi < DateTime.Now)
                {
                    TahminiBitisTarihi = DateTime.Now.AddHours(Math.Max(1, tahminiSaat));
                }
            }
            else
            {
                TahminiBitisTarihi = DateTime.Now.AddHours(tahminiSaat);
            }
        }

        IscilikUcreti = decimal.Round(iscilikUcreti, 2);
        ParcaToplami = decimal.Round(parcaToplami, 2);
        GenelToplam = decimal.Round(ParcaToplami + IscilikUcreti, 2);
    }

    public void Tamamla()
    {
        Tamamla(ServisNotu);
    }

    public void Tamamla(string servisNotu)
    {
        if (Durum != ServisDurumu.Islemde)
        {
            throw new InvalidOperationException($"Yalnızca 'İşlemde' durumundaki kayıt tamamlanabilir. Mevcut durum: {DurumAdi}");
        }

        if (!UstaId.HasValue)
        {
            throw new InvalidOperationException("Usta atanmamış servis kaydı tamamlanamaz.");
        }

        if (string.IsNullOrWhiteSpace(servisNotu))
        {
            throw new InvalidOperationException("Bakımı tamamlamak için servis notu/açıklaması girilmelidir.");
        }

        ServisNotu = servisNotu.Trim();
        Durum = ServisDurumu.Tamamlandi;
        TamamlanmaTarihi = DateTime.Now;
    }

    public void TeslimEt()
    {
        if (Durum == ServisDurumu.TeslimEdildi)
        {
            throw new InvalidOperationException("Bu araç daha önce teslim edilmiştir. Tekrar teslim edilemez.");
        }

        if (Durum != ServisDurumu.Tamamlandi)
        {
            throw new InvalidOperationException($"Yalnızca 'Tamamlandı' durumundaki araç teslim edilebilir. Mevcut durum: {DurumAdi}");
        }

        Durum = ServisDurumu.TeslimEdildi;
        TeslimTarihi = DateTime.Now;
    }

    public void ParcaKalemleriniYukle(IEnumerable<ServisParcaKalemi> kalemler)
    {
        _parcaKalemleri.Clear();
        _parcaKalemleri.AddRange(kalemler);
    }
}
