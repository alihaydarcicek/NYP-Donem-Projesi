using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.Entities.Interfaces;

public interface IUstaRepository
{
    List<Usta> Listele(bool sadeceAktif = true);
    Usta? IdIleGetir(int id);
    Usta? AdSoyadIleGetir(string adSoyad);
    int Ekle(Usta usta);
    void Guncelle(Usta usta);
    void PasifeAl(int id);
    void AktifEt(int id);
}
