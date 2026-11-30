using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hastaKayit2026.Models;

public class TamirBakim
{
    public long TamirBakimId { get; set; }

    //    İki tür tamir kaydı var:
    //    1) Kayıtlı hasta  → HastaId dolu; ad, telefon Hasta tablosundan gelir.
    //    2) Dışarıdan hasta → HastaId boş; ad soyad ve telefon aşağıdaki
    //       DisHasta* alanlarında tutulur (hasta kaydı açmaya gerek yok).
    //    Hangisinin zorunlu olduğu controller'da (IliskiKontrolAsync) denetlenir.
    [Display(Name = "Kayıtlı Hasta")]
    public long? HastaId { get; set; }

    [StringLength(200)]
    [Display(Name = "Hasta Ad Soyad")]
    public string? DisHastaAdSoyad { get; set; }

    [StringLength(20)]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası yazın.")]
    [Display(Name = "Hasta Telefonu")]
    public string? DisHastaTelefon { get; set; }

    [NotMapped]
    public bool DisaridanMi { get; set; }

    [Display(Name = "Stoktaki Cihaz")]
    public long? StokId { get; set; }

    [Required(ErrorMessage = "Marka adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Marka")]
    public string MarkaAd { get; set; } = "";

    [Required(ErrorMessage = "Model adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Model")]
    public string ModelAd { get; set; } = "";

    [Required(ErrorMessage = "Seri numarası zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Seri Numarası")]
    public string SeriNumarasi { get; set; } = "";

    [Required(ErrorMessage = "Servis firması zorunludur.")]
    [StringLength(200)]
    [Display(Name = "Servis Firması")]
    public string ServisFirmasi { get; set; } = "";

    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required]
    [Display(Name = "Durum")]
    public Durum Durum { get; set; } = Durum.Beklemede;

    [Display(Name = "Tamir Bakım İşlemi")]
    public string? TamirBakimIslemi { get; set; }

    [Required(ErrorMessage = "Tamir bakım fiyatı zorunludur.")]
    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Tamir bakım fiyatı negatif olamaz.")]
    [Display(Name = "Tamir Bakım Fiyatı")]
    public decimal TamirBakimFiyati { get; set; } = 0;

    [Display(Name = "Yapılan İşlem")]
    public string? YapilanIslem { get; set; }

    [Display(Name = "Arıza Açıklaması")]
    public string? ArizaAciklamasi { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public bool AktifMi { get; set; } = true;

    // ── Navigasyon ───────────────────────────────────────────
    [Display(Name = "Hasta")]
    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public Hasta? Hasta { get; set; }

    [Display(Name = "Stok")]
    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public Stok? Stok { get; set; }

    // ── Hesaplanan özellikler ────────────────────────────────
    // ⚠️ [NotMapped] — EF bunları sütun sanmasın.

    /// <summary>Durumun ekranda görünecek adı.</summary>
    [NotMapped]
    public string DurumAdi => Durum switch
    {
        Durum.Beklemede => "Beklemede",
        Durum.DevamEdiyor => "Devam ediyor",
        Durum.Tamamlandi => "Tamamlandı",
        Durum.Reddedildi => "Reddedildi",
        _ => "Bilinmiyor"
    };

    /// <summary>Durumun Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string DurumRenk => Durum switch
    {
        Durum.Beklemede => "secondary",
        Durum.DevamEdiyor => "info",
        Durum.Tamamlandi => "success",
        Durum.Reddedildi => "danger",
        _ => "light"
    };

    /// <summary>Kayıt dışarıdan gelen bir hastaya mı ait?</summary>
    [NotMapped]
    public bool DisHastaMi => !HastaId.HasValue;

    /// <summary>Ekranda görünecek hasta adı (kayıtlı ya da dışarıdan).</summary>
    [NotMapped]
    public string HastaGorunenAd => Hasta?.TamAd ?? DisHastaAdSoyad ?? "";

    /// <summary>Ekranda görünecek hasta telefonu (kayıtlı ya da dışarıdan).</summary>
    [NotMapped]
    public string? HastaGorunenTelefon => Hasta?.HastaTelefon ?? DisHastaTelefon;

    /// <summary>Cihazın tam adı (marka + model).</summary>
    [NotMapped]
    public string CihazAdi => MarkaAd + " " + ModelAd;
}
