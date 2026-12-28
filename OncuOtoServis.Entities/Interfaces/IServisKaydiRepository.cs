using OncuOtoServis.Entities.Enums;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.Entities.Interfaces;

public interface IServisKaydiRepository
{
    List<ServisKaydi> Listele(string? arama = null, ServisDurumu? durum = null, int? ustaId = null, IslemTuruKodu? islemTuru = null);
    ServisKaydi? IdIleGetir(int id);
    bool AracinAktifKaydiVarMi(int aracId);
    List<ServisKaydi> UstaninAktifKayitlariniGetir(int ustaId);
    int Ekle(ServisKaydi kayit);
    void UstaAtaVeIslemeAl(ServisKaydi kayit);
    List<ServisParcaKalemi> ParcaKalemleriniGetir(int servisKaydiId);
    ServisParcaKalemi? ParcaKalemiIdIleGetir(int kalemId);
    int ParcaEkleVeStokDus(ServisKaydi kayit, ServisParcaKalemi kalem);
    void ParcaCikarVeStokIadeEt(ServisKaydi kayit, int kalemId, int parcaId, int iadeAdet);
    void TamamlaVeAracKmGuncelle(ServisKaydi kayit, Arac arac);
    void TeslimEt(ServisKaydi kayit);
    void KaydiReddetVeParcalariIadeEt(ServisKaydi kayit);
}
