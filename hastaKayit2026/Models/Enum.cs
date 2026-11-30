namespace hastaKayit2026.Models;

public enum Durum
{
    Beklemede,
    DevamEdiyor,
    Tamamlandi,
    Reddedildi
}

public enum StokDurum
{
    Stokta,
    Satildi
}
public enum HastaIslem
{
    CihazDeneme,
    IsitmeTesti,
    Kalip,
    Montaj,
    Ayar,
    Pil,
    TamirBakim

}

public enum RandevuIslem
{
    CihazDeneme,
    TamirBakim,
    Kalip,
    Montaj,
    Ayar,
    IsitmeTesti,
    BirinciAyKontrol,
    UcuncuAyKontrol,
    AltinciAyKontrol,
    Kontrol

}

// Metin olarak saklanır (DbContext'te ayarlanıyor)
public enum Cinsiyet
{
    Erkek,
    Kadin
}

// Metin olarak saklanır (DbContext'te ayarlanıyor)
public enum CihazYon
{
    Sag,
    Sol,
    Cift
}

public enum OdemeYontemi
{
    Nakit = 1,
    KrediKarti = 2,
    Hesap = 3,
    Karma = 4
}