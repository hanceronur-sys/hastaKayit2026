using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

// ⭐ [AllowAnonymous] ŞART!
//    Program.cs'te tüm uygulamayı "giriş zorunlu" yapacağız.
//    Bu controller muaf olmazsa, giriş sayfasına girmek için
//    giriş yapmak gerekir → SONSUZ DÖNGÜ.
[AllowAnonymous]
public class HesapController : Controller
{
    private readonly HastaKayitDbContext _db;
    private readonly ILogger<HesapController> _gunluk;

    public HesapController(HastaKayitDbContext db, ILogger<HesapController> gunluk)
    {
        _db = db;
        _gunluk = gunluk;
    }

    // ══════════════════════════════════════════════════════
    //  GİRİŞ FORMU
    //  GET: /Hesap/Giris
    // ══════════════════════════════════════════════════════
    [HttpGet]
    public IActionResult Giris(string? donusUrl = null)
    {
        // Zaten girmişse formu gösterme
        if (User.Identity != null && User.Identity.IsAuthenticated)
            return RedirectToAction("Index", "Home");

        ViewBag.DonusUrl = donusUrl;
        return View();
    }

    // ══════════════════════════════════════════════════════
    //  GİRİŞİ İŞLE
    //  POST: /Hesap/Giris
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(HizSiniri.Giris)]   // aynı IP'den dakikada en fazla 5 deneme (Program.cs)
    public async Task<IActionResult> Giris(GirisViewModel model, string? donusUrl = null)
    {
        ViewBag.DonusUrl = donusUrl;

        if (!ModelState.IsValid)
            return View(model);

        Kullanici? kullanici = await _db.Kullanicilar
            .FirstOrDefaultAsync(k => k.KullaniciAdi == model.KullaniciAdi);

        // Kullanıcı yoksa da şifre doğrulaması kadar süre harca:
        // yanıt süresinden "bu kullanıcı adı var mı" anlaşılmasın.
        bool sifreDogru = kullanici != null
            ? SifreYardimcisi.Dogrula(kullanici.SifreHash, model.Sifre)
            : SifreYardimcisi.SahteDogrula(model.Sifre);

        if (kullanici == null || !sifreDogru)
        {
            _gunluk.LogWarning("Başarısız giriş denemesi: {kullanici} (IP: {ip})",
                model.KullaniciAdi, HttpContext.Connection.RemoteIpAddress);

            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        var iddialar = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
            new Claim(ClaimTypes.Name, kullanici.AdSoyad),
            new Claim("KullaniciAdi", kullanici.KullaniciAdi)
        };

        var kimlik = new ClaimsIdentity(iddialar,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var ozellikler = new AuthenticationProperties
        {
            IsPersistent = model.BeniHatirla,   // tarayıcı kapansa da yaşasın mı?
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(kimlik),
            ozellikler);

        // Sadece kendi sitemize dön (açık yönlendirme / phishing koruması)
        if (!string.IsNullOrEmpty(donusUrl) && Url.IsLocalUrl(donusUrl))
            return LocalRedirect(donusUrl);

        return RedirectToAction("Index", "Home");
    }

    // ══════════════════════════════════════════════════════
    //  ÇIKIŞ
    //  POST: /Hesap/Cikis
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Bilgi"] = "Oturumunuz kapatıldı.";
        return RedirectToAction(nameof(Giris));
    }
}