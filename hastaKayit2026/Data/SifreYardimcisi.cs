using hastaKayit2026.Models;
using Microsoft.AspNetCore.Identity;

namespace hastaKayit2026.Data;

public static class SifreYardimcisi
{
    private static readonly PasswordHasher<Kullanici> _hasher = new();

    // Var olmayan kullanıcı için karşılaştırılacak sahte özet (bkz. SahteDogrula)
    private static readonly string _sahteHash = Hashle(Guid.NewGuid().ToString());

    public static string Hashle(string sifre)
        => _hasher.HashPassword(null!, sifre);

    public static bool Dogrula(string sifreHash, string girilenSifre)
    {
        var sonuc = _hasher.VerifyHashedPassword(null!, sifreHash, girilenSifre);
        return sonuc != PasswordVerificationResult.Failed;
    }

    /// <summary>
    /// Gerçek doğrulamayla aynı süreyi harcar, her zaman false döner.
    /// Kullanıcı bulunamadığında çağrılır → yanıt süresi kullanıcı adının varlığını ele vermez.
    /// </summary>
    public static bool SahteDogrula(string girilenSifre)
    {
        Dogrula(_sahteHash, girilenSifre);
        return false;
    }
}
