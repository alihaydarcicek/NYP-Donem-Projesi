namespace OncuOtoServis.Entities.Models;

public class BaglantiSonucu
{
    public bool Basarili { get; private set; }
    public string Mesaj { get; private set; }

    public BaglantiSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }
}
