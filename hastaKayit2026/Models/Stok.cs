using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hastaKayit2026.Models;

public class Stok
{
    public long StokId { get; set; }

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

    [Required(ErrorMessage = "Cihaz adet zorunludur.")]
    [Range(1, int.MaxValue, ErrorMessage = "Cihaz adeti en az 1 olmalıdır.")]
    [Display(Name = "Cihaz Adet")]
    public int CihazAdet { get; set; } = 1;

    [Required(ErrorMessage = "Tedarikçi adı zorunludur.")]
    [StringLength(200)]
    [Display(Name = "Tedarikçi Adı")]
    public string TedarikciAdi { get; set; } = "";


    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required]
    [Display(Name = "Durum")]
    public StokDurum Durum { get; set; } = StokDurum.Stokta;

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public bool AktifMi { get; set; } = true;

    // ══════════════════════════════════════════════════════════
    //  HESAPLANAN ÖZELLİKLER
    // ══════════════════════════════════════════════════════════

    /// <summary>Durumun ekranda görünecek adı.</summary>
    [NotMapped]
    public string DurumAdi => Durum switch
    {
        StokDurum.Stokta => "Stokta",
        StokDurum.Satildi => "Satıldı",
        _ => "Bilinmiyor"
    };

    /// <summary>Durumun Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string DurumRenk => Durum switch
    {
        StokDurum.Stokta => "secondary",
        StokDurum.Satildi => "success",
        _ => "light"
    };

    // Navigasyon özellikleri

    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public List<Satis> Satislar { get; set; } = new();

    // Çift taraflı satışlarda bu cihazın SOL kulak cihazı olarak satıldığı kayıtlar
    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public List<Satis> IkinciSatislar { get; set; } = new();

    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public List<TamirBakim> TamirBakimlar { get; set; } = new();


    // Hesaplanan özellik

    [NotMapped]
    public string TamAd => MarkaAd + " " + ModelAd;

}