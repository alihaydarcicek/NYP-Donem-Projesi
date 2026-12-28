using OncuOtoServis.Entities.Interfaces;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.BLL.Services;

public sealed class ParcaService
{
    public const int KritikStokEsigi = 5;

    private readonly IParcaRepository _parcaRepository;

    public ParcaService(IParcaRepository parcaRepository)
    {
        _parcaRepository = parcaRepository;
    }

    public IslemSonucu<List<Parca>> Listele(string? arama = null, bool sadeceKritikStok = false, bool sadeceAktif = true)
    {
        try
        {
            return IslemSonucu<List<Parca>>.Basari(_parcaRepository.Listele(arama, sadeceKritikStok, KritikStokEsigi, sadeceAktif));
        }
        catch (Exception ex)
        {
            return IslemSonucu<List<Parca>>.Hata($"Parçalar listelenemedi: {ex.Message}");
        }
    }

    public IslemSonucu<Parca> Ekle(string parcaKodu, string parcaAdi, decimal birimFiyat, int stokAdedi)
    {
        try
        {
            string temizKod = (parcaKodu != null ? parcaKodu : string.Empty).Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(temizKod) && _parcaRepository.KodIleGetir(temizKod) != null)
            {
                return IslemSonucu<Parca>.Hata($"'{temizKod}' kodlu parça sistemde zaten kayıtlıdır.");
            }

            Parca yeniParca = new Parca(parcaKodu != null ? parcaKodu : string.Empty, parcaAdi, birimFiyat, stokAdedi);
            int id = _parcaRepository.Ekle(yeniParca);
            Parca? kaydedilen = _parcaRepository.IdIleGetir(id);
            return IslemSonucu<Parca>.Basari(kaydedilen != null ? kaydedilen : yeniParca, $"Parça başarıyla eklendi: {yeniParca.ParcaAdi}");
        }
        catch (ArgumentException ex)
        {
            return IslemSonucu<Parca>.Hata(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return IslemSonucu<Parca>.Hata(ex.Message);
        }
        catch (Exception ex)
        {
            return IslemSonucu<Parca>.Hata($"Parça eklenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu Guncelle(int id, string parcaKodu, string parcaAdi, decimal birimFiyat)
    {
        try
        {
            Parca? mevcut = _parcaRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Güncellenecek parça bulunamadı.");
            }

            string temizKod = (parcaKodu != null ? parcaKodu : string.Empty).Trim().ToUpperInvariant();
            Parca? ayniKod = _parcaRepository.KodIleGetir(temizKod);
            if (ayniKod != null && ayniKod.Id != id)
            {
                return IslemSonucu.Hata($"'{temizKod}' kodu başka bir parçada kayıtlıdır.");
            }

            mevcut.BilgileriGuncelle(parcaKodu != null ? parcaKodu : string.Empty, parcaAdi, birimFiyat);
            _parcaRepository.Guncelle(mevcut);
            return IslemSonucu.Basari("Parça bilgileri başarıyla güncellendi.");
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
            return IslemSonucu.Hata($"Parça güncellenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu StokEkle(int parcaId, int adet)
    {
        try
        {
            Parca? mevcut = _parcaRepository.IdIleGetir(parcaId);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Parça bulunamadı.");
            }

            if (!mevcut.Aktif)
            {
                return IslemSonucu.Hata("Pasif parçaya stok girişi yapılamaz.");
            }

            mevcut.StokEkle(adet);
            _parcaRepository.StokGuncelle(parcaId, mevcut.StokAdedi);
            return IslemSonucu.Basari($"'{mevcut.ParcaAdi}' stoğu güncellendi. Yeni stok: {mevcut.StokAdedi} adet.");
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
            return IslemSonucu.Hata($"Stok eklenirken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu PasifeAl(int id)
    {
        try
        {
            Parca? mevcut = _parcaRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Pasife alınacak parça bulunamadı.");
            }

            if (!mevcut.Aktif)
            {
                return IslemSonucu.Hata($"'{mevcut.ParcaAdi}' zaten pasif durumdadır.");
            }

            mevcut.PasifeAl();
            _parcaRepository.PasifeAl(id);
            return IslemSonucu.Basari($"'{mevcut.ParcaAdi}' pasife alındı.");
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Parça pasife alınırken hata oluştu: {ex.Message}");
        }
    }

    public IslemSonucu AktifEt(int id)
    {
        try
        {
            Parca? mevcut = _parcaRepository.IdIleGetir(id);
            if (mevcut == null)
            {
                return IslemSonucu.Hata("Aktif edilecek parça bulunamadı.");
            }

            if (mevcut.Aktif)
            {
                return IslemSonucu.Hata($"'{mevcut.ParcaAdi}' zaten aktif durumdadır.");
            }

            mevcut.AktifEt();
            _parcaRepository.AktifEt(id);
            return IslemSonucu.Basari($"'{mevcut.ParcaAdi}' tekrar aktif edildi.");
        }
        catch (Exception ex)
        {
            return IslemSonucu.Hata($"Parça aktif edilirken hata oluştu: {ex.Message}");
        }
    }
}
