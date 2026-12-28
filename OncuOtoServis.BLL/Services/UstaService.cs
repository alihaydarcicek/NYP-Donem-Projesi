using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.BLL.Services;

public sealed class UstaService
{
    public const int MaksimumAktifArac = 3;

    private readonly IUstaRepository _ustaRepository;
    private readonly IServisKaydiRepository _servisKaydiRepository;

    public UstaService(IUstaRepository ustaRepository, IServisKaydiRepository servisKaydiRepository)
    {
        _ustaRepository = ustaRepository;
        _servisKaydiRepository = servisKaydiRepository;
    }

    public IslemSonucu<List<Usta>> Listele(bool sadeceAktif = true)
    {
        try
        {
            return IslemSonucu<List<Usta>>.Basari(_ustaRepository.Listele(sadeceAktif));
        }
        catch (Exception ex)
        {
            return IslemSonucu<List<Usta>>.Hata($"Ustalar listelenemedi: {ex.Message}");
        }
    }

    public IslemSonucu<List<ServisKaydi>> UstaninAktifAraclariniGetir(int ustaId)
    {
        try
        {
            return IslemSonucu<List<ServisKaydi>>.Basari(_servisKaydiRepository.UstaninAktifKayitlariniGetir(ustaId));
        }
        catch (Exception ex)
        {
            return IslemSonucu<List<ServisKaydi>>.Hata($"Ustanın aktif araçları alınamadı: {ex.Message}");
        }
    }

    public IslemSonucu<Usta> Ekle(string adSoyad, string uzmanlikAlani, string telefon)
    {
        try
        {
            string temizAd = (adSoyad != null ? adSoyad : string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(temizAd) && _ustaRepository.AdSoyadIleGetir(temizAd) != null)
            {
                return IslemSonucu<Usta>.Hata($"'{temizAd}' adlı usta sistemde zaten kayıtlıdır.");
            }

            Usta yeniUsta = new Usta(adSoyad != null ? adSoyad : string.Empty, uzmanlikAlani, telefon);
            int id = _ustaRepository.Ekle(yeniUsta);
            Usta? kaydedilen = _ustaRepository.IdIleGetir(id);
            return IslemSonucu<Usta>.Basari(kaydedilen != null ? kaydedilen : yeniUsta, $"Usta başarıyla eklendi: {yeniUsta.AdSoyad}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<Usta>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<Usta>.Hata($"Usta eklenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu Guncelle(int id, string adSoyad, string uzmanlikAlani, string telefon)
    {
        try
        {
            Usta? mevcut = _ustaRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Güncellenecek usta bulunamadı.");
            }

            string temizAd = (adSoyad != null ? adSoyad : string.Empty).Trim();
            Usta? ayni = string.IsNullOrWhiteSpace(temizAd) ? null : _ustaRepository.AdSoyadIleGetir(temizAd);
            if (ayni != null && ayni.Id != id)
            {
                return IslemSonucu.Hata($"'{temizAd}' adlı usta sistemde zaten kayıtlıdır.");
            }

            mevcut.BilgileriGuncelle(adSoyad != null ? adSoyad : string.Empty, uzmanlikAlani, telefon);
            _ustaRepository.Guncelle(mevcut);
            return IslemSonucu.Basari("Usta bilgileri başarıyla güncellendi.");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Usta güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu PasifeAl(int id)
    {
        try
        {
            Usta? mevcut = _ustaRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Pasife alınacak usta bulunamadı.");
            }

            if (!mevcut.Aktif)
            {
                return IslemSonucu.Hata($"'{mevcut.AdSoyad}' zaten pasif durumdadır.");
            }

            List<ServisKaydi> aktifAraclar = _servisKaydiRepository.UstaninAktifKayitlariniGetir(id);
            if (aktifAraclar.Count > 0)
            {
                return IslemSonucu.Hata($"Bu ustanın üzerinde {aktifAraclar.Count} aktif araç bulunduğundan pasife alınamaz.");
            }

            mevcut.PasifeAl();
            _ustaRepository.PasifeAl(id);
            return IslemSonucu.Basari($"'{mevcut.AdSoyad}' pasife alındı.");
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Usta pasife alınırken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu AktifEt(int id)
    {
        try
        {
            Usta? mevcut = _ustaRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Aktif edilecek usta bulunamadı.");
            }

            if (mevcut.Aktif)
            {
                return IslemSonucu.Hata($"'{mevcut.AdSoyad}' zaten aktif durumdadır.");
            }

            mevcut.AktifEt();
            _ustaRepository.AktifEt(id);
            return IslemSonucu.Basari($"'{mevcut.AdSoyad}' tekrar aktif edildi.");
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Usta aktif edilirken hata oluştu: {ex.Message}");
        }
    }
}
