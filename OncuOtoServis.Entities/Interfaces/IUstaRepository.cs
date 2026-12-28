using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.Entities.Interfaces;

public interface IUstaRepository
{
    List<Usta> Listele(bool sadeceAktif = true);
    Usta? IdIleGetir(int id);
    int Ekle(Usta usta);
    void Guncelle(Usta usta);
    void PasifeAl(int id);
}
