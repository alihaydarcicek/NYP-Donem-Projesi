using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.Entities.Interfaces;

public interface IParcaRepository
{
    List<Parca> Listele(string? arama = null, bool sadeceKritikStok = false, int kritikEsik = 5, bool sadeceAktif = true);
    Parca? IdIleGetir(int id);
    Parca? KodIleGetir(string parcaKodu);
    int Ekle(Parca parca);
    void Guncelle(Parca parca);
    void StokGuncelle(int parcaId, int yeniStokAdedi);
    void PasifeAl(int id);
    void AktifEt(int id);
}
