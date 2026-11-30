using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hastaKayit2026.Models;

public class Satis : IValidatableObject
{
    public long SatisId { get; set; }

    [Required(ErrorMessage = "Hasta seçmelisiniz.")]
    [Display(Name = "Hasta")]
    public long HastaId { get; set; }

    [Required(ErrorMessage = "Cihaz seçmelisiniz.")]
    [Display(Name = "Stoktaki Cihaz")]
    public long StokId { get; set; }

    //    Çift taraflı satışta İKİNCİ kulağın cihazı (Sol kulak).
    //    Her seri numaralı cihaz yalnızca bir kez satılabilir; bu yüzden
    //    çift satışta iki AYRI stok kaydı seçilir ve ikisi de stoktan düşer.
    //    Tek taraflı satışta boş (null) kalır.
    [Display(Name = "Sol Kulak Cihazı")]
    public long? IkinciStokId { get; set; }

    [Required(ErrorMessage = "Satış tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Satış Tarihi")]
    public DateTime SatisTarihi { get; set; }

    // enum — metin olarak saklanacak (DbContext'te ayarlanıyor)
    [Required(ErrorMessage = "Cihaz yönü seçmelisiniz.")]
    [Display(Name = "Cihaz yönü")]
    public CihazYon CihazYon { get; set; } = CihazYon.Sag;

    [Required(ErrorMessage = "Sigorta kurum adı zorunludur.")]
    [StringLength(200)]
    [Display(Name = "Sigorta Kurum Adı")]
    public string SigortaKurumAdi { get; set; } = "";

    //  enum — sayı (int) olarak saklanacak (DbContext'te ayarlanıyor)
    [Display(Name = "Ödeme Yöntemi")]
    public OdemeYontemi OdemeYontemi { get; set; } = OdemeYontemi.Nakit;

    // ── ÖDEME DAĞILIMI ───────────────────────────────────────

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Nakit tutarı negatif olamaz.")]
    [Display(Name = "Nakit")]
    public decimal NakitTutar { get; set; } = 0;

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Kredi kartı tutarı negatif olamaz.")]
    [Display(Name = "Kredi Kartı")]
    public decimal KrediKartiTutar { get; set; } = 0;

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Hesap tutarı negatif olamaz.")]
    [Display(Name = "Hesap")]
    public decimal HesapTutar { get; set; } = 0;

    /// <summary>Girilen ödeme tutarlarının toplamı.</summary>
    [NotMapped]
    public decimal OdenenToplam => NakitTutar + KrediKartiTutar + HesapTutar;

    [Required(ErrorMessage = "Satış adet zorunludur.")]
    [Range(1, 2, ErrorMessage = "Satış adeti 1 veya 2 olmalıdır.")]
    [Display(Name = "Satış Adeti")]
    public int SatisAdet { get; set; } = 1;

    // ══════════════════════════════════════════════════════
    //  FİYAT ALANLARI
    // ══════════════════════════════════════════════════════

    [Required(ErrorMessage = "Liste fiyatı zorunludur.")]
    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Liste fiyatı negatif olamaz.")]
    [Display(Name = "Liste Fiyatı")]
    public decimal ListeFiyati { get; set; } = 0;

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "SGK ödemesi negatif olamaz.")]
    [Display(Name = "SGK Ödemesi")]
    public decimal SGKOdemesi { get; set; } = 0;

    [Range(typeof(decimal), "0", "100", ErrorMessage = "İndirim yüzdesi 0 ile 100 arasında olmalıdır.")]
    [Display(Name = "İndirim (%)")]
    public decimal IndirimYuzde { get; set; } = 0;

    /// <summary>Hesaplanır: ListeFiyati − SGKOdemesi</summary>
    [Display(Name = "Satış Fiyatı")]
    public decimal SatisFiyati { get; set; } = 0;

    /// <summary>Hesaplanır: SatisFiyati × IndirimYuzde / 100</summary>
    [Display(Name = "İndirim (TL)")]
    public decimal IndirimTL { get; set; } = 0;

    /// <summary>Hesaplanır: (SatisFiyati − IndirimTL) × SatisAdet</summary>
    [Display(Name = "Toplam Tutar")]
    public decimal ToplamTutar { get; set; } = 0;

    [Required(ErrorMessage = "Teslim tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Teslim tarihi")]
    public DateTime TeslimTarihi { get; set; }

    [Display(Name = "İcmal")]
    public string? Icmal { get; set; }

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

    [Display(Name = "Sol Kulak Cihazı")]
    [BindNever]   // formdan bağlanmaz: ilişkili kayıt enjekte edilemesin (overposting)
    public Stok? IkinciStok { get; set; }

    /// <summary>Bu satışta stoktan düşen cihazların id'leri (1 veya 2 tane).</summary>
    [NotMapped]
    public IEnumerable<long> StokIdleri =>
        IkinciStokId.HasValue ? new[] { StokId, IkinciStokId.Value } : new[] { StokId };

    public static int AdetHesapla(CihazYon yon) => yon == CihazYon.Cift ? 2 : 1;

    // ── Hesaplama ────────────────────────────────────────────

    public void Hesapla()
    {
        SatisAdet   = AdetHesapla(CihazYon);
        if (CihazYon != CihazYon.Cift)
            IkinciStokId = null;

        SatisFiyati =Yuvarla(ListeFiyati - SGKOdemesi);
        IndirimTL   = Yuvarla(SatisFiyati * IndirimYuzde / 100m);
        ToplamTutar = Yuvarla((SatisFiyati - IndirimTL) * SatisAdet);

        NakitTutar      = Yuvarla(NakitTutar);
        KrediKartiTutar = Yuvarla(KrediKartiTutar);
        HesapTutar      = Yuvarla(HesapTutar);
        OdemeYontemi    = OdemeYontemiBelirle();
    }

    private OdemeYontemi OdemeYontemiBelirle()
    {
        var dolular = new List<OdemeYontemi>();
        if (NakitTutar > 0)      dolular.Add(OdemeYontemi.Nakit);
        if (KrediKartiTutar > 0) dolular.Add(OdemeYontemi.KrediKarti);
        if (HesapTutar > 0)      dolular.Add(OdemeYontemi.Hesap);

        return dolular.Count switch
        {
            0 => OdemeYontemi == OdemeYontemi.Karma ? OdemeYontemi.Nakit : OdemeYontemi,
            1 => dolular[0],
            _ => OdemeYontemi.Karma
        };
    }

    /// <summary>Kayıtlı alanları değiştirmeden toplam tutarı hesaplar (doğrulama için).</summary>
    private decimal ToplamTutarHesapla()
    {
        decimal satisFiyati = Yuvarla(ListeFiyati - SGKOdemesi);
        decimal indirimTL   = Yuvarla(satisFiyati * IndirimYuzde / 100m);
        return Yuvarla((satisFiyati - indirimTL) * AdetHesapla(CihazYon));
    }

    private static decimal Yuvarla(decimal deger)
        => Math.Round(deger, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Alanlar arası kurallar (tek alan öznitelikleriyle yazılamayanlar).
    /// ModelState.IsValid kontrolünde otomatik çalışır.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SGKOdemesi > ListeFiyati)
        {
            yield return new ValidationResult(
                "SGK ödemesi liste fiyatından büyük olamaz.",
                new[] { nameof(SGKOdemesi) });
        }

        if (TeslimTarihi.Date < SatisTarihi.Date)
        {
            yield return new ValidationResult(
                "Teslim tarihi satış tarihinden önce olamaz.",
                new[] { nameof(TeslimTarihi) });
        }

        // Çift taraflı satış: her kulak için AYRI seri numaralı cihaz
        if (CihazYon == CihazYon.Cift)
        {
            if (!IkinciStokId.HasValue)
            {
                yield return new ValidationResult(
                    "Çift taraflı satışta sol kulak için ikinci bir cihaz seçmelisiniz.",
                    new[] { nameof(IkinciStokId) });
            }
            else if (IkinciStokId.Value == StokId)
            {
                yield return new ValidationResult(
                    "Aynı seri numaralı cihaz iki kulağa satılamaz. Farklı bir cihaz seçin.",
                    new[] { nameof(IkinciStokId) });
            }
        }

        // ⭐ Ödeme dağılımı toplam tutarla birebir tutmalı
        decimal toplam = ToplamTutarHesapla();
        decimal odenen = Yuvarla(NakitTutar) + Yuvarla(KrediKartiTutar) + Yuvarla(HesapTutar);
        if (odenen != toplam)
        {
            yield return new ValidationResult(
                $"Ödeme tutarlarının toplamı ({odenen:C2}) toplam tutara ({toplam:C2}) eşit olmalıdır. " +
                $"Fark: {(toplam - odenen):C2}",
                new[] { nameof(NakitTutar) });
        }
    }

    // ── Hesaplanan görüntü özellikleri ───────────────────────
    
    /// <summary>Cihaz yönünün ekranda görünecek adı.</summary>
    [NotMapped]
    public string CihazYonAdi => CihazYon switch
    {
        CihazYon.Sag => "Sağ",
        CihazYon.Sol => "Sol",
        CihazYon.Cift => "Çift (Sağ + Sol)",
        _ => "Bilinmiyor"
    };

    /// <summary>Ödeme yönteminin ekranda görünecek adı.</summary>
    [NotMapped]
    public string OdemeYontemiAdi => OdemeYontemi switch
    {
        OdemeYontemi.Nakit => "Nakit",
        OdemeYontemi.KrediKarti => "Kredi Kartı",
        OdemeYontemi.Hesap => "Hesap",
        OdemeYontemi.Karma => "Karma",
        _ => "Bilinmiyor"
    };

    /// <summary>
    /// Ödemenin ayrıntılı açıklaması: "Nakit 500,00 ₺ + Kredi Kartı 260,00 ₺".
    /// Tek yöntemle ödenmişse sadece yöntem adını döner.
    /// </summary>
    [NotMapped]
    public string OdemeDetayi
    {
        get
        {
            if (OdemeYontemi != OdemeYontemi.Karma)
                return OdemeYontemiAdi;

            var parcalar = new List<string>();
            if (NakitTutar > 0)      parcalar.Add($"Nakit {NakitTutar:C2}");
            if (KrediKartiTutar > 0) parcalar.Add($"Kredi Kartı {KrediKartiTutar:C2}");
            if (HesapTutar > 0)      parcalar.Add($"Hesap {HesapTutar:C2}");
            return string.Join(" + ", parcalar);
        }
    }

    /// <summary>Ödeme yönteminin Bootstrap renk sınıfı.</summary>
    [NotMapped]
    public string OdemeYontemiRenk => OdemeYontemi switch
    {
        OdemeYontemi.Nakit => "secondary",
        OdemeYontemi.KrediKarti => "warning",
        OdemeYontemi.Hesap => "success",
        OdemeYontemi.Karma => "info",
        _ => "light"
    };
}
