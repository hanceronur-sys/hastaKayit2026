using Microsoft.AspNetCore.Mvc.Rendering;
using hastaKayit2026.Models;

namespace hastaKayit2026.Data;

public static class SecimListeleri
{
    private static List<SelectListItem> Olustur<T>(Func<T, string> adGetir) where T : struct, Enum
        => Enum.GetValues<T>()
            .Select(d => new SelectListItem(adGetir(d), d.ToString()))
            .ToList();

    public static List<SelectListItem> Durumlar()
        => Olustur<Durum>(d => new Randevu { Durum = d }.DurumAdi);

    public static List<SelectListItem> StokDurumlari()
        => Olustur<StokDurum>(d => new Stok { Durum = d }.DurumAdi);

    public static List<SelectListItem> HastaIslemleri()
        => Olustur<HastaIslem>(d => new Hasta { HastaIslem = d }.IslemAdi);

    public static List<SelectListItem> RandevuIslemleri()
        => Olustur<RandevuIslem>(d => new Randevu { RandevuIslem = d }.IslemAdi);

    public static List<SelectListItem> Cinsiyetler()
        => Olustur<Cinsiyet>(d => new Hasta { HastaCinsiyet = d }.CinsiyetAdi);

    public static List<SelectListItem> CihazYonleri()
        => Olustur<CihazYon>(d => new Satis { CihazYon = d }.CihazYonAdi);

    public static List<SelectListItem> OdemeYontemleri()
        => Olustur<OdemeYontemi>(d => new Satis { OdemeYontemi = d }.OdemeYontemiAdi);

    public static List<SelectListItem> UlasimKanallari()
        => new[] { "Tavsiye", "İnternet", "Sosyal medya", "Doktor yönlendirmesi", "Tabela / Yoldan geçerken", "Diğer" }
            .Select(k => new SelectListItem(k, k))
            .ToList();
}
