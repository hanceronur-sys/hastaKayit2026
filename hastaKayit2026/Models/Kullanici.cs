using System.ComponentModel.DataAnnotations;

namespace hastaKayit2026.Models;

public class Kullanici
{
    public long KullaniciId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Kullanıcı adı")]
    public string KullaniciAdi { get; set; } = "";

    [Required]
    [StringLength(255)]
    public string SifreHash { get; set; } = "";     // şifrenin kendisi değil, özeti

    [Required]
    [StringLength(255)]
    [Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public bool AktifMi { get; set; } = true;
}


/// <summary>
/// Giriş formunun taşıyıcısı — veritabanı tablosu DEĞİL.
/// Bu yüzden DbContext'te DbSet'i yok.
/// </summary>
public class GirisViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı gerekli.")]
    [StringLength(100)]
    [Display(Name = "Kullanıcı adı")]
    public string KullaniciAdi { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli.")]
    [StringLength(100)]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }
}

public class SifreDegistirViewModel
{
    [Required(ErrorMessage = "Mevcut şifrenizi yazın.")]
    [StringLength(100)]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut şifreniz")]
    public string MevcutSifre { get; set; } = "";

    [Required(ErrorMessage = "Yeni şifreyi yazın.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Şifre en az 8 karakter olmalı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre")]
    public string YeniSifre { get; set; } = "";

    [Required(ErrorMessage = "Yeni şifreyi tekrar yazın.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni şifre (tekrar)")]
    [Compare(nameof(YeniSifre), ErrorMessage = "Şifreler eşleşmiyor.")]
    public string YeniSifreTekrar { get; set; } = "";
}