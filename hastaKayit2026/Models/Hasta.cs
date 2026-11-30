using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hastaKayit2026.Models;

public class Hasta
{
    public long HastaId { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad")]
    public string HastaAd { get; set; } = "";

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Soyad")]
    public string HastaSoyad { get; set; } = "";

   
    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum tarihi")]
    public DateTime HastaDogumTarihi { get; set; }

    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required(ErrorMessage = "Cinsiyet seçmelisiniz.")]
    [Display(Name = "Cinsiyet")]
    public Cinsiyet HastaCinsiyet { get; set; }

    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required]
    [Display(Name = "Hasta İşlem")]
    public HastaIslem HastaIslem { get; set; } = HastaIslem.CihazDeneme;

    // ⭐ enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required]
    [Display(Name = "Durum")]
    public Durum Durum { get; set; } = Durum.Beklemede;


    [Required(ErrorMessage = "Adres zorunludur.")]
    [StringLength(500)]
    [Display(Name = "Adres")]
    public string HastaAdres { get; set; } = "";

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string HastaTelefon { get; set; } = "";

    // İsteğe bağlı — doluysa benzersiz olmalı (DbContext'te filtreli index)
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(255)]
    [Display(Name = "E-posta")]
    public string? HastaEposta { get; set; }

    [Required(ErrorMessage = "TC kimlik numarası zorunludur.")]
    [RegularExpression(@"^[1-9][0-9]{10}$",
        ErrorMessage = "TC kimlik numarası 11 haneli olmalı ve 0 ile başlamamalıdır.")]
    [StringLength(11)]
    [Display(Name = "TC kimlik no")]
    public string HastaTc { get; set; } = "";

    // İsteğe bağlı — yeni hastanın henüz cihazı olmayabilir
    [StringLength(200)]
    [Display(Name = "Verilen Cihaz")]
    public string? VerilenCihaz { get; set; }

    // Para alanları decimal olmalı (double yuvarlama hatası yapar)
    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Satış fiyatı negatif olamaz.")]
    [Display(Name = "Satış Fiyatı")]
    public decimal? SatisFiyati { get; set; }

    [Display(Name = "Bize Nasıl Ulaştınız?")]
    public string? BizeNasilUlastiniz { get; set; }


    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }
    public bool AktifMi { get; set; } = true;

    // ── Navigasyon ───────────────────────────────────────────
    // ── Hesaplanan özellik ───────────────────────────────────

    /// <summary>İşlemin ekranda görünecek adı.</summary>
    [NotMapped]
    public string IslemAdi => HastaIslem switch
    {
        HastaIslem.CihazDeneme  => "Cihaz Deneme",
        HastaIslem.IsitmeTesti   => "İşitme Testi",
        HastaIslem.Kalip => "Kalıp",
        HastaIslem.Montaj  => "Montaj",
        HastaIslem.Ayar   => "Ayar",
        HastaIslem.Pil => "Pil",
        HastaIslem.TamirBakim => "Tamir Bakım",
        _              => "Bilinmiyor"
    };

    /// <summary>İşlemin Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string IslemRenk => HastaIslem switch
    {
        HastaIslem.CihazDeneme  => "secondary",
        HastaIslem.IsitmeTesti   => "warning",
        HastaIslem.Kalip => "danger",
        HastaIslem.Montaj  => "primary",
        HastaIslem.Ayar   => "success",
        HastaIslem.Pil => "info",
        HastaIslem.TamirBakim => "dark",
        _              => "light"
    };

    /// <summary>Cinsiyetin ekranda görünecek adı.</summary>
    [NotMapped]
    public string CinsiyetAdi => HastaCinsiyet switch
    {
        Cinsiyet.Erkek => "Erkek",
        Cinsiyet.Kadin => "Kadın",
        _              => "Bilinmiyor"
    };

    /// <summary>Durumun ekranda görünecek adı.</summary>
    [NotMapped]
    public string DurumAdi => Durum switch
    {
        Durum.Beklemede   => "Beklemede",
        Durum.DevamEdiyor => "Devam ediyor",
        Durum.Tamamlandi  => "Tamamlandı",
        Durum.Reddedildi  => "Reddedildi",
        _                 => "Bilinmiyor"
    };

    /// <summary>Durumun Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string DurumRenk => Durum switch
    {
        Durum.Beklemede   => "secondary",
        Durum.DevamEdiyor => "info",
        Durum.Tamamlandi  => "success",
        Durum.Reddedildi  => "danger",
        _                 => "light"
    };
    
    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public List<Satis> Satislar { get; set; } = new();

    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public List<TamirBakim> TamirBakimlar { get; set; } = new();

    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public List<Randevu> Randevular { get; set; } = new();

    [NotMapped]
    public string TamAd => HastaAd + " " + HastaSoyad;

    /// <summary>Bugünkü yaş (doğum günü henüz gelmediyse bir eksik).</summary>
    [NotMapped]
    public int Yas
    {
        get
        {
            var bugun = DateTime.Today;
            int yas = bugun.Year - HastaDogumTarihi.Year;
            if (HastaDogumTarihi.Date > bugun.AddYears(-yas))
                yas--;
            return yas;
        }
    }
}