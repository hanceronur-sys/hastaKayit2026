namespace hastaKayit2026.Models;

public class DashboardViewModel
{
    // Üst kartlar
    public int HastaSayisi { get; set; }
    public int StoktakiCihazSayisi { get; set; }
    public int SatisSayisi { get; set; }
    public int AcikTamirBakimSayisi { get; set; }
    public int BekleyenRandevuSayisi { get; set; }
    public int BugunkuRandevuSayisi { get; set; }

    public List<SatisDagilim> SatisDagilimlari { get; set; } = new();
    public List<StokDagilim> StokDagilimlari { get; set; } = new();
    public List<RandevuDagilim> RandevuDagilimlari { get; set; } = new();
    public List<CinsiyetDagilim> CinsiyetDagilimlari { get; set; } = new();
    public List<SonHasta> SonEklenenHastalar { get; set; } = new();
    public List<YaklasanRandevu> YaklasanRandevular { get; set; } = new();
}

/// <summary>Aylık satış özeti.</summary>
public class SatisDagilim
{
    public int Yil { get; set; }
    public int Ay { get; set; }
    public int SatisSayisi { get; set; }
    public decimal ToplamTutar { get; set; }

    public string AyAdi => new DateTime(Yil, Ay, 1).ToString("MMMM yyyy");
}

/// <summary>Stok durumuna göre cihaz sayısı.</summary>
public class StokDagilim
{
    public string DurumAdi { get; set; } = "";
    public string Renk { get; set; } = "secondary";
    public int CihazSayisi { get; set; }
}

/// <summary>Randevu işlem türüne göre dağılım.</summary>
public class RandevuDagilim
{
    public string IslemAdi { get; set; } = "";
    public string Renk { get; set; } = "secondary";
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }

    public int Yuzde => ToplamRandevu == 0 ? 0 : TamamlananRandevu * 100 / ToplamRandevu;
}

public class CinsiyetDagilim
{
    public string Cinsiyet { get; set; } = "";
    public int HastaSayisi { get; set; }
}

public class SonHasta
{
    public long HastaId { get; set; }
    public string TamAd { get; set; } = "";
    public string? VerilenCihaz { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class YaklasanRandevu
{
    public long RandevuId { get; set; }
    public string HastaTamAd { get; set; } = "";
    public string IslemAdi { get; set; } = "";
    public string IslemRenk { get; set; } = "secondary";
    public DateTime RandevuZamani { get; set; }

    public bool BugunMu => RandevuZamani.Date == DateTime.Today;
}
