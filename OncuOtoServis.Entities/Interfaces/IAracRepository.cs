using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.Entities.Interfaces;

public interface IAracRepository
{
    List<Arac> Listele(string? arama = null, bool sadeceAktif = true);
    Arac? IdIleGetir(int id);
    Arac? PlakaIleGetir(string plaka);
    int Ekle(Arac arac);
    void Guncelle(Arac arac);
    void KmGuncelle(int aracId, int guncelKm, int? sonBakimKm);
    void PasifeAl(int id);
    void AktifEt(int id);
}
