namespace hastaKayit2026.Models;
public class StokModelOzeti
{
    public string MarkaAd { get; set; } = "";
    public string ModelAd { get; set; } = "";

    /// <summary>Bu modelde kaç kayıt (seri numarası) var.</summary>
    public int CihazSayisi { get; set; }

    /// <summary>Stoktaki cihazların CihazAdet toplamı (satılanlar listeye girmez).</summary>
    public int ToplamAdet { get; set; }

    public string TamAd => MarkaAd + " " + ModelAd;
}
