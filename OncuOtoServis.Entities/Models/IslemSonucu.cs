namespace OncuOtoServis.Entities.Models;

public class IslemSonucu
{
    public bool Basarili { get; private set; }
    public string Mesaj { get; private set; } = string.Empty;

    private IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public static IslemSonucu Basari(string mesaj = "İşlem başarıyla tamamlandı.")
    {
        return new IslemSonucu(true, mesaj);
    }

    public static IslemSonucu Hata(string mesaj)
    {
        return new IslemSonucu(false, mesaj);
    }
}

public class IslemSonucu<T>
{
    public bool Basarili { get; private set; }
    public string Mesaj { get; private set; } = string.Empty;
    public T? Veri { get; private set; }

    private IslemSonucu(bool basarili, string mesaj, T? veri)
    {
        Basarili = basarili;
        Mesaj = mesaj;
        Veri = veri;
    }

    public static IslemSonucu<T> Basari(T veri, string mesaj = "İşlem başarıyla tamamlandı.")
    {
        return new IslemSonucu<T>(true, mesaj, veri);
    }

    public static IslemSonucu<T> Hata(string mesaj)
    {
        return new IslemSonucu<T>(false, mesaj, default);
    }
}
