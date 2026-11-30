namespace hastaKayit2026.Data;

/// <summary>Liste sayfalarının ortak sayfalama hesabı.</summary>
public static class Sayfalama
{
    public const int SayfaBoyutu = 10;

    /// <summary>
    /// Sayfa numarasını 1..ToplamSayfa aralığına sıkıştırır.
    /// ?sayfa=-5 veya ?sayfa=2147483647 gibi değerler taşma/boş sayfa üretmesin.
    /// </summary>
    public static (int Sayfa, int ToplamSayfa) Hesapla(int sayfa, int toplamKayit)
    {
        int toplamSayfa = (int)Math.Ceiling((double)toplamKayit / SayfaBoyutu);
        return (Math.Clamp(sayfa, 1, Math.Max(toplamSayfa, 1)), toplamSayfa);
    }

    public static IQueryable<T> SayfayiAl<T>(this IQueryable<T> sorgu, int sayfa)
        => sorgu.Skip((sayfa - 1) * SayfaBoyutu).Take(SayfaBoyutu);
}

/// <summary>Program.cs'te tanımlanan hız sınırlama politikalarının adları.</summary>
public static class HizSiniri
{
    public const string Giris = "giris";
}
