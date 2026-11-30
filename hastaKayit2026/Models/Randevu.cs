using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hastaKayit2026.Models;

public class Randevu
{
    public long RandevuId { get; set; }

    // Randevu yalnızca kayıtlı hastaya açılır.
    // Ad, soyad, telefon, TC bilgileri Hasta tablosundan gelir (Hasta navigasyonu).
    [Required(ErrorMessage = "Hasta seçmelisiniz.")]
    [Display(Name = "Hasta")]
    public long HastaId { get; set; }

    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required]
    [Display(Name = "Randevu İşlem")]
    public RandevuIslem RandevuIslem { get; set; } = RandevuIslem.CihazDeneme;

    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required]
    [Display(Name = "Durum")]
    public Durum Durum { get; set; } = Durum.Beklemede;

    [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Randevu tarihi")]
    public DateTime RandevuTarihi { get; set; }

    [Required(ErrorMessage = "Randevu saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Randevu saati")]
    public TimeSpan RandevuSaati { get; set; }

    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public bool AktifMi { get; set; } = true;

    // ── Navigasyon ───────────────────────────────────────────
    
    [Display(Name = "Hasta")]
    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public Hasta? Hasta { get; set; }

    // ── Hesaplanan özellikler ────────────────────────────────

    /// <summary>Randevu işleminin ekranda görünecek adı.</summary>
    [NotMapped]
    public string IslemAdi => RandevuIslem switch
    {
        RandevuIslem.CihazDeneme => "Cihaz Deneme",
        RandevuIslem.TamirBakim => "Tamir Bakım",
        RandevuIslem.Kalip => "Kalıp",
        RandevuIslem.Montaj => "Montaj",
        RandevuIslem.Ayar => "Ayar",
        RandevuIslem.IsitmeTesti => "İşitme Testi",
        RandevuIslem.BirinciAyKontrol => "Birinci Ay Kontrol",
        RandevuIslem.UcuncuAyKontrol => "Üçüncü Ay Kontrol",
        RandevuIslem.AltinciAyKontrol => "Altıncı Ay Kontrol",
        RandevuIslem.Kontrol => "Kontrol",
        _ => "Bilinmiyor"
    };

    /// <summary>Randevu işleminin Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string IslemRenk => RandevuIslem switch
    {
        RandevuIslem.CihazDeneme => "secondary",
        RandevuIslem.TamirBakim => "warning",
        RandevuIslem.Kalip => "danger",
        RandevuIslem.Montaj => "primary",
        RandevuIslem.Ayar => "success",
        RandevuIslem.IsitmeTesti => "info",
        RandevuIslem.BirinciAyKontrol => "dark",
        RandevuIslem.UcuncuAyKontrol => "dark",
        RandevuIslem.AltinciAyKontrol => "dark",
        RandevuIslem.Kontrol => "dark",
        _ => "light"
    };

    /// <summary>Durumun ekranda görünecek adı.</summary>
    [NotMapped]
    public string DurumAdi => Durum switch
    {
        Durum.Beklemede => "Beklemede",
        Durum.DevamEdiyor => "Devam ediyor",
        Durum.Tamamlandi => "Tamamlandı",
        Durum.Reddedildi => "Reddedildi",
        _                => "Bilinmiyor"
    };

    /// <summary>Durumun Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string DurumRenk => Durum switch
    {
        Durum.Beklemede => "secondary",
        Durum.DevamEdiyor => "info",
        Durum.Tamamlandi => "success",
        Durum.Reddedildi => "danger",
        _                => "light"
    };

    /// <summary>Randevunun tam zamanı (tarih + saat).</summary>
    [NotMapped]
    public DateTime RandevuZamani => RandevuTarihi.Date + RandevuSaati;
}
