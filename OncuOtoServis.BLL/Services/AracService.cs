using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.BLL.Services;

public sealed class AracService
{
    private readonly IAracRepository _aracRepository;
    private readonly IServisKaydiRepository _servisKaydiRepository;

    public AracService(IAracRepository aracRepository, IServisKaydiRepository servisKaydiRepository)
    {
        _aracRepository = aracRepository;
        _servisKaydiRepository = servisKaydiRepository;
    }

    public IslemSonucu<List<Arac>> Listele(string? arama = null, bool sadeceAktif = true)
    {
        try
        {
            return IslemSonucu<List<Arac>>.Basari(_aracRepository.Listele(arama, sadeceAktif));
        }
        catch (Exception ex)
        {
            return IslemSonucu<List<Arac>>.Hata($"Araçlar listelenemedi: {ex.Message}");
        }
    }

    public IslemSonucu<Arac> IdIleGetir(int id)
    {
        try
        {
            Arac? arac = _aracRepository.IdIleGetir(id);
            return arac == null
                ? IslemSonucu<Arac>.Hata("Araç bulunamadı.")
                : IslemSonucu<Arac>.Basari(arac);
        }
        catch (Exception ex)
        {
            return IslemSonucu<Arac>.Hata($"Araç bilgisi alınamadı: {ex.Message}");
        }
    }

    public IslemSonucu<Arac> Ekle(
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
        try
        {
            string normalizePlaka = Arac.PlakaNormalizeEt(plaka != null ? plaka : string.Empty);
            if (!string.IsNullOrWhiteSpace(normalizePlaka) && _aracRepository.PlakaIleGetir(normalizePlaka) != null)
            {
                return IslemSonucu<Arac>.Hata($"'{normalizePlaka}' plakalı araç sistemde zaten kayıtlıdır.");
            }

            Arac yeniArac = new Arac(plaka != null ? plaka : string.Empty, marka, model, modelYili, musteriAdi, musteriTelefon, sonBakimKm, guncelKm, bakimPeriyoduKm);
            int yeniId = _aracRepository.Ekle(yeniArac);
            Arac? kaydedilen = _aracRepository.IdIleGetir(yeniId);
            return IslemSonucu<Arac>.Basari(kaydedilen != null ? kaydedilen : yeniArac, $"Araç başarıyla eklendi: {yeniArac.Plaka}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<Arac>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<Arac>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<Arac>.Hata($"Araç eklenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu Guncelle(
        int id,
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
        try
        {
            Arac? mevcut = _aracRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Güncellenecek araç bulunamadı.");
            }

            string normalizePlaka = Arac.PlakaNormalizeEt(plaka != null ? plaka : string.Empty);
            Arac? ayniPlaka = _aracRepository.PlakaIleGetir(normalizePlaka);
            if (ayniPlaka != null && ayniPlaka.Id != id)
            {
                return IslemSonucu.Hata($"'{normalizePlaka}' plakası başka bir araçta kayıtlıdır.");
            }

            mevcut.BilgileriGuncelle(plaka != null ? plaka : string.Empty, marka, model, modelYili, musteriAdi, musteriTelefon, sonBakimKm, guncelKm, bakimPeriyoduKm);
            _aracRepository.Guncelle(mevcut);
            return IslemSonucu.Basari("Araç bilgileri başarıyla güncellendi.");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Araç güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu PasifeAl(int id)
    {
        try
        {
            Arac? mevcut = _aracRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Pasife alınacak araç bulunamadı.");
            }

            if (!mevcut.Aktif)
            {
                return IslemSonucu.Hata($"'{mevcut.Plaka}' plakalı araç zaten pasif durumdadır.");
            }

            if (_servisKaydiRepository.AracinAktifKaydiVarMi(id))
            {
                return IslemSonucu.Hata("Bu aracın aktif (Kabul Edildi veya İşlemde) servis kaydı bulunduğundan pasife alınamaz.");
            }

            mevcut.PasifeAl();
            _aracRepository.PasifeAl(id);
            return IslemSonucu.Basari($"'{mevcut.Plaka}' plakalı araç pasife alındı.");
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Araç pasife alınırken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu AktifEt(int id)
    {
        try
        {
            Arac? mevcut = _aracRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Aktif edilecek araç bulunamadı.");
            }

            if (mevcut.Aktif)
            {
                return IslemSonucu.Hata($"'{mevcut.Plaka}' plakalı araç zaten aktif durumdadır.");
            }

            mevcut.AktifEt();
            _aracRepository.AktifEt(id);
            return IslemSonucu.Basari($"'{mevcut.Plaka}' plakalı araç tekrar aktif edildi.");
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Araç aktif edilirken hata oluştu: {ex.Message}");
        }
    }
}
