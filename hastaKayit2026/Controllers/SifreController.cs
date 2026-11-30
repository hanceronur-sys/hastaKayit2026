using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;


[Route("sifre")]
public class SifreController : Controller
{
    private readonly HastaKayitDbContext _db;
    private readonly ILogger<SifreController> _gunluk;

    public SifreController(HastaKayitDbContext db, ILogger<SifreController> gunluk)
    {
        _db = db;
        _gunluk = gunluk;
    }

    // GET: /sifre
    [HttpGet("")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Şifre değiştir";
        return View(new SifreDegistirViewModel());
    }

    // POST: /sifre
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SifreDegistirViewModel model)
    {
        ViewData["Title"] = "Şifre değiştir";

        if (!ModelState.IsValid)
            return View(model);

        // ── 1) Kullanıcıyı ÇEREZDEN oku ──────────────────────
        string? kimlikMetni = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!long.TryParse(kimlikMetni, out long kullaniciId))
            return Forbid();

        var kullanici = await _db.Kullanicilar
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId);

        if (kullanici == null)
            return Forbid();

        // ── 2) ⭐ MEVCUT ŞİFREYİ DOĞRULA ─────────────────────
        if (!SifreYardimcisi.Dogrula(kullanici.SifreHash, model.MevcutSifre))
        {
            // Hatayı MevcutSifre alanına bağlıyoruz ki kırmızı
            // yazı doğru kutunun altında çıksın.
            ModelState.AddModelError(nameof(model.MevcutSifre),
                "Mevcut şifreniz hatalı.");

            _gunluk.LogWarning(
                "Hatalı mevcut şifre ile değiştirme denemesi: {kullanici} (IP: {ip})",
                kullanici.KullaniciAdi, HttpContext.Connection.RemoteIpAddress);

            return View(model);
        }

        // ── 3) Yeni şifre eskisiyle aynı mı? ─────────────────
        if (SifreYardimcisi.Dogrula(kullanici.SifreHash, model.YeniSifre))
        {
            ModelState.AddModelError(nameof(model.YeniSifre),
                "Yeni şifre eskisiyle aynı olamaz.");
            return View(model);
        }

        // ── 4) Değiştir ──────────────────────────────────────
        kullanici.SifreHash = SifreYardimcisi.Hashle(model.YeniSifre);
        await _db.SaveChangesAsync();

        _gunluk.LogInformation("Şifre değiştirildi: {kullanici} (IP: {ip})",
            kullanici.KullaniciAdi, HttpContext.Connection.RemoteIpAddress);

        TempData["Basarili"] = "Şifreniz değiştirildi.";
        return RedirectToAction(nameof(Index));
    }
}