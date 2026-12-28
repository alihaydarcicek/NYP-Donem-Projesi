using OncuOtoServis.Entities.Enums;
using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.IslemTurleri;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.BLL.Services;

public sealed class ServisService
{
    private readonly IServisKaydiRepository _servisKaydiRepository;
    private readonly IAracRepository _aracRepository;
    private readonly IUstaRepository _ustaRepository;
    private readonly IParcaRepository _parcaRepository;

    public ServisService(
        IServisKaydiRepository servisKaydiRepository,
        IAracRepository aracRepository,
        IUstaRepository ustaRepository,
        IParcaRepository parcaRepository)
    {
        _servisKaydiRepository = servisKaydiRepository;
        _aracRepository = aracRepository;
        _ustaRepository = ustaRepository;
        _parcaRepository = parcaRepository;
    }

    public IslemSonucu<List<ServisKaydi>> Listele(
        string? arama = null,
        ServisDurumu? durum = null,
        int? ustaId = null,
        IslemTuruKodu? islemTuru = null)
    {
        try
        {
            return IslemSonucu<List<ServisKaydi>>.Basari(_servisKaydiRepository.Listele(arama, durum, ustaId, islemTuru));
        }
        catch (Exception ex)
        {
            return IslemSonucu<List<ServisKaydi>>.Hata($"Servis kayıtları listelenemedi: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> DetayGetir(int servisKaydiId)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            return kayit == null
                ? IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.")
                : IslemSonucu<ServisKaydi>.Basari(kayit);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Servis detayı alınamadı: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> AracKabulEt(int aracId, int guncelKm, IslemTuruKodu islemTuruKodu, string sikayetAciklama)
    {
        try
        {
            Arac? arac = _aracRepository.IdIleGetir(aracId);
            if (arac == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Seçilen araç bulunamadı.");
            }

            if (!arac.Aktif)
            {
                return IslemSonucu<ServisKaydi>.Hata("Pasif durumdaki araç için servis kaydı açılamaz.");
            }

            if (guncelKm <= 0)
            {
                return IslemSonucu<ServisKaydi>.Hata("Geçersiz kilometre! Güncel KM sıfırdan büyük olmalıdır.");
            }

            if (guncelKm < arac.SonBakimKm)
            {
                return IslemSonucu<ServisKaydi>.Hata(
                    $"Geçersiz kilometre! Girilen KM ({guncelKm:N0} km), aracın son bakım kilometresinden ({arac.SonBakimKm:N0} km) küçük olamaz.");
            }

            if (guncelKm < arac.GuncelKm)
            {
                return IslemSonucu<ServisKaydi>.Hata(
                    $"Geçersiz kilometre! Girilen KM ({guncelKm:N0} km), aracın sistemdeki güncel kilometresinden ({arac.GuncelKm:N0} km) küçük olamaz.");
            }

            if (_servisKaydiRepository.AracinAktifKaydiVarMi(aracId))
            {
                return IslemSonucu<ServisKaydi>.Hata(
                    $"'{arac.Plaka}' plakalı aracın zaten aktif (Kabul Edildi veya İşlemde) bir servis kaydı bulunmaktadır. İkinci bir aktif kayıt açılamaz.");
            }

            ServisIslemTuru islemTuru = ServisIslemTuruFabrikasi.Olustur(islemTuruKodu);
            ServisKaydi kayit = new ServisKaydi();

            if (islemTuruKodu == IslemTuruKodu.PeriyodikBakim)
            {
                int katEdilenKm = guncelKm - arac.SonBakimKm;
                if (katEdilenKm < arac.BakimPeriyoduKm)
                {
                    int kalanKm = arac.PeriyodikBakimaKalanKm(guncelKm);
                    string redNedeni = $"Periyodik bakım kilometresi dolmadı. Kalan: {kalanKm:N0} km (Kat edilen: {katEdilenKm:N0} / {arac.BakimPeriyoduKm:N0} km)";
                    kayit.Reddet(aracId, islemTuruKodu, guncelKm, sikayetAciklama, redNedeni);
                    int redId = _servisKaydiRepository.Ekle(kayit);
                    ServisKaydi? redKayit = _servisKaydiRepository.IdIleGetir(redId);
                    return IslemSonucu<ServisKaydi>.Basari(
                        redKayit != null ? redKayit : kayit,
                        $"REDDEDİLDİ: {redNedeni}");
                }
            }

            int temelSure = islemTuru.TahminiSureHesapla(0);
            decimal temelIscilik = islemTuru.IscilikUcretiHesapla(0);
            kayit.KabulEt(aracId, islemTuruKodu, guncelKm, sikayetAciklama, temelSure, temelIscilik);
            int yeniId = _servisKaydiRepository.Ekle(kayit);
            ServisKaydi? kaydedilen = _servisKaydiRepository.IdIleGetir(yeniId);

            return IslemSonucu<ServisKaydi>.Basari(
                kaydedilen != null ? kaydedilen : kayit,
                $"KABUL EDİLDİ: {arac.Plaka} - {islemTuru.Ad} | Tahmini temel süre: {temelSure} saat | Temel işçilik: {temelIscilik:N2} TL");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Servis kabul işlemi sırasında hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> UstaAtaVeIslemeAl(int servisKaydiId, int ustaId)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            if (kayit == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.");
            }

            if (kayit.Durum != ServisDurumu.KabulEdildi)
            {
                return IslemSonucu<ServisKaydi>.Hata(
                    $"Yalnızca 'Kabul Edildi' durumundaki kayda usta atanabilir. Mevcut durum: {kayit.DurumAdi}");
            }

            Usta? usta = _ustaRepository.IdIleGetir(ustaId);
            if (usta == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Seçilen usta bulunamadı.");
            }

            if (!usta.Aktif)
            {
                return IslemSonucu<ServisKaydi>.Hata("Pasif durumdaki ustaya araç atanamaz.");
            }

            if (usta.AktifAracSayisi >= UstaService.MaksimumAktifArac)
            {
                List<string> musaitUstaAdlari = new List<string>();
                foreach (Usta digerUsta in _ustaRepository.Listele(true))
                {
                    if (digerUsta.Id != ustaId && digerUsta.AktifAracSayisi < UstaService.MaksimumAktifArac)
                    {
                        musaitUstaAdlari.Add(digerUsta.AdSoyad);
                    }
                }

                string oneri = musaitUstaAdlari.Count > 0
                    ? $" Lütfen müsait olan diğer ustaya yönlendiriniz: {string.Join(", ", musaitUstaAdlari)}."
                    : " Şu anda tüm ustaların kapasitesi doludur.";

                return IslemSonucu<ServisKaydi>.Hata(
                    $"'{usta.AdSoyad}' kapasitesi dolu ({usta.AktifAracSayisi}/{UstaService.MaksimumAktifArac} aktif araç).{oneri}");
            }

            ServisIslemTuru islemTuru = ServisIslemTuruFabrikasi.Olustur(kayit.IslemTuru);
            int toplamParcaAdedi = 0;
            foreach (ServisParcaKalemi kalem in kayit.ParcaKalemleri)
            {
                toplamParcaAdedi += kalem.Adet;
            }

            int tahminiSaat = islemTuru.TahminiSureHesapla(toplamParcaAdedi);
            decimal iscilikUcreti = islemTuru.IscilikUcretiHesapla(toplamParcaAdedi);

            kayit.UstayaAta(ustaId, tahminiSaat, iscilikUcreti);
            kayit.IslemeAl();
            _servisKaydiRepository.UstaAtaVeIslemeAl(kayit);

            ServisKaydi? guncel = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            return IslemSonucu<ServisKaydi>.Basari(
                guncel != null ? guncel : kayit,
                $"'{usta.AdSoyad}' atandı ve araç işleme alındı. Tahmini süre: {tahminiSaat} saat | Tahmini bitiş: {kayit.TahminiBitisTarihi:dd.MM.yyyy HH:mm}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Usta atama sırasında hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> ParcaEkle(int servisKaydiId, int parcaId, int adet)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            if (kayit == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.");
            }

            if (kayit.Durum != ServisDurumu.KabulEdildi && kayit.Durum != ServisDurumu.Islemde)
            {
                return IslemSonucu<ServisKaydi>.Hata($"Bu durumdaki ({kayit.DurumAdi}) servis kaydına parça eklenemez.");
            }

            if (adet <= 0)
            {
                return IslemSonucu<ServisKaydi>.Hata("Parça adedi sıfırdan büyük olmalıdır.");
            }

            Parca? parca = _parcaRepository.IdIleGetir(parcaId);
            if (parca == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Seçilen parça bulunamadı.");
            }

            if (!parca.Aktif)
            {
                return IslemSonucu<ServisKaydi>.Hata("Pasif durumdaki parça servise eklenemez.");
            }

            if (adet > parca.StokAdedi)
            {
                return IslemSonucu<ServisKaydi>.Hata($"Yetersiz stok! Mevcut: {parca.StokAdedi}, İstenen: {adet}");
            }

            parca.StokDus(adet);

            ServisParcaKalemi yeniKalem = new ServisParcaKalemi(servisKaydiId, parca.Id, parca.ParcaKodu, parca.ParcaAdi, adet, parca.BirimFiyat);

            decimal yeniParcaToplami = 0m;
            int toplamParcaAdedi = 0;
            foreach (ServisParcaKalemi mevcutKalem in kayit.ParcaKalemleri)
            {
                yeniParcaToplami += mevcutKalem.ToplamTutar;
                toplamParcaAdedi += mevcutKalem.Adet;
            }

            yeniParcaToplami += yeniKalem.ToplamTutar;
            toplamParcaAdedi += yeniKalem.Adet;

            ServisIslemTuru islemTuru = ServisIslemTuruFabrikasi.Olustur(kayit.IslemTuru);
            int tahminiSaat = islemTuru.TahminiSureHesapla(toplamParcaAdedi);
            decimal iscilikUcreti = islemTuru.IscilikUcretiHesapla(toplamParcaAdedi);

            kayit.MaliyetVeSureGuncelle(tahminiSaat, iscilikUcreti, yeniParcaToplami);
            _servisKaydiRepository.ParcaEkleVeStokDus(kayit, yeniKalem);

            ServisKaydi? guncel = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            return IslemSonucu<ServisKaydi>.Basari(
                guncel != null ? guncel : kayit,
                $"{adet} adet '{parca.ParcaAdi}' eklendi ve stoktan düşüldü. Kalan stok: {parca.StokAdedi}. Güncel tahmini süre: {tahminiSaat} saat.");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Parça eklenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> ParcaCikar(int servisKaydiId, int kalemId)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            if (kayit == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.");
            }

            if (kayit.Durum != ServisDurumu.KabulEdildi && kayit.Durum != ServisDurumu.Islemde)
            {
                return IslemSonucu<ServisKaydi>.Hata($"Bu durumdaki ({kayit.DurumAdi}) servis kaydından parça çıkarılamaz.");
            }

            ServisParcaKalemi? kalem = null;
            decimal yeniParcaToplami = 0m;
            int toplamParcaAdedi = 0;

            foreach (ServisParcaKalemi k in kayit.ParcaKalemleri)
            {
                if (k.Id == kalemId)
                {
                    kalem = k;
                }
                else
                {
                    yeniParcaToplami += k.ToplamTutar;
                    toplamParcaAdedi += k.Adet;
                }
            }

            if (kalem == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Çıkarılacak parça kalemi bulunamadı.");
            }

            ServisIslemTuru islemTuru = ServisIslemTuruFabrikasi.Olustur(kayit.IslemTuru);
            int tahminiSaat = islemTuru.TahminiSureHesapla(toplamParcaAdedi);
            decimal iscilikUcreti = islemTuru.IscilikUcretiHesapla(toplamParcaAdedi);

            kayit.MaliyetVeSureGuncelle(tahminiSaat, iscilikUcreti, yeniParcaToplami);
            _servisKaydiRepository.ParcaCikarVeStokIadeEt(kayit, kalem.Id, kalem.ParcaId, kalem.Adet);

            ServisKaydi? guncel = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            return IslemSonucu<ServisKaydi>.Basari(
                guncel != null ? guncel : kayit,
                $"{kalem.Adet} adet '{kalem.ParcaAdi}' servisten çıkarıldı ve stoğa iade edildi.");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Parça çıkarılırken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> BakimiTamamla(int servisKaydiId, string servisNotu)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            if (kayit == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.");
            }

            Arac? arac = _aracRepository.IdIleGetir(kayit.AracId);
            if (arac == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Araca ait kayıt bulunamadı.");
            }

            kayit.Tamamla(servisNotu);
            bool periyodikBakimMi = kayit.IslemTuru == IslemTuruKodu.PeriyodikBakim;
            int yeniKm = Math.Max(arac.GuncelKm, kayit.GirisKm);
            arac.KmGuncelle(yeniKm, periyodikBakimMi);

            _servisKaydiRepository.TamamlaVeAracKmGuncelle(kayit, arac);

            ServisKaydi? guncel = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            string kmMesaji = periyodikBakimMi
                ? $" Aracın son bakım ve güncel KM değeri {arac.SonBakimKm:N0} km olarak güncellendi."
                : $" Aracın güncel KM değeri {arac.GuncelKm:N0} km olarak güncellendi.";

            return IslemSonucu<ServisKaydi>.Basari(guncel != null ? guncel : kayit, $"Bakım tamamlandı.{kmMesaji}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Bakım tamamlanırken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> AraciTeslimEt(int servisKaydiId)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            if (kayit == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.");
            }

            kayit.TeslimEt();
            _servisKaydiRepository.TeslimEt(kayit);

            ServisKaydi? guncel = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            return IslemSonucu<ServisKaydi>.Basari(
                guncel != null ? guncel : kayit,
                $"'{kayit.AracPlaka}' plakalı araç teslim edildi. Teslim tarihi: {kayit.TeslimTarihi:dd.MM.yyyy HH:mm}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Araç teslim edilirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu<ServisKaydi> KaydiIptalEt(int servisKaydiId, string iptalNedeni)
    {
        try
        {
            ServisKaydi? kayit = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            if (kayit == null)
            {
                return IslemSonucu<ServisKaydi>.Hata("Servis kaydı bulunamadı.");
            }

            if (kayit.Durum != ServisDurumu.KabulEdildi)
            {
                return IslemSonucu<ServisKaydi>.Hata(
                    $"Yalnızca 'Kabul Edildi' durumundaki kayıt iptal edilebilir. Mevcut durum: {kayit.DurumAdi}");
            }

            int iadeEdilenParcaSayisi = 0;
            foreach (ServisParcaKalemi kalem in kayit.ParcaKalemleri)
            {
                iadeEdilenParcaSayisi += kalem.Adet;
            }

            string temizNeden = string.IsNullOrWhiteSpace(iptalNedeni) ? "Servis kabul iptal edildi." : iptalNedeni.Trim();
            kayit.Reddet(temizNeden);
            _servisKaydiRepository.KaydiReddetVeParcalariIadeEt(kayit);

            ServisKaydi? guncel = _servisKaydiRepository.IdIleGetir(servisKaydiId);
            string ekBilgi = iadeEdilenParcaSayisi > 0
                ? $" Eklenmiş {iadeEdilenParcaSayisi} adet parça stoğa iade edildi."
                : string.Empty;

            return IslemSonucu<ServisKaydi>.Basari(
                guncel != null ? guncel : kayit,
                $"'{kayit.AracPlaka}' plakalı aracın servis kaydı iptal edildi.{ekBilgi}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<ServisKaydi>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<ServisKaydi>.Hata($"Servis kaydı iptal edilirken hata oluştu: {ex.Message}");
        }
    }
}
