using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

public class HomeController : Controller
{
    private readonly HastaKayitDbContext _db;

    public HomeController(HastaKayitDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var bugun = DateTime.Today;

        var model = new DashboardViewModel
        {
            HastaSayisi = await _db.Hastalar.CountAsync(),
            StoktakiCihazSayisi = await _db.Stoklar.CountAsync(s => s.Durum == StokDurum.Stokta),
            SatisSayisi = await _db.Satislar.CountAsync(),
            AcikTamirBakimSayisi = await _db.TamirBakimlar
                .CountAsync(t => t.Durum == Durum.Beklemede || t.Durum == Durum.DevamEdiyor),
            BekleyenRandevuSayisi = await _db.Randevular
                .CountAsync(r => r.Durum == Durum.Beklemede && r.RandevuTarihi >= bugun),
            BugunkuRandevuSayisi = await _db.Randevular
                .CountAsync(r => r.RandevuTarihi == bugun && r.Durum != Durum.Reddedildi),
        };

        // Son 6 ayın satışları
        var altiAyOnce = new DateTime(bugun.Year, bugun.Month, 1).AddMonths(-5);
        model.SatisDagilimlari = await _db.Satislar
            .Where(s => s.SatisTarihi >= altiAyOnce)
            .GroupBy(s => new { s.SatisTarihi.Year, s.SatisTarihi.Month })
            .Select(g => new SatisDagilim
            {
                Yil = g.Key.Year,
                Ay = g.Key.Month,
                SatisSayisi = g.Count(),
                ToplamTutar = g.Sum(s => s.ToplamTutar)
            })
            .OrderBy(x => x.Yil).ThenBy(x => x.Ay)
            .ToListAsync();

        var stokGruplari = await _db.Stoklar
            .GroupBy(s => s.Durum)
            .Select(g => new { Durum = g.Key, Sayi = g.Count() })
            .ToListAsync();
        model.StokDagilimlari = stokGruplari
            .Select(g =>
            {
                var ornek = new Stok { Durum = g.Durum };
                return new StokDagilim { DurumAdi = ornek.DurumAdi, Renk = ornek.DurumRenk, CihazSayisi = g.Sayi };
            })
            .ToList();

        var randevuGruplari = await _db.Randevular
            .GroupBy(r => r.RandevuIslem)
            .Select(g => new
            {
                Islem = g.Key,
                Toplam = g.Count(),
                Tamamlanan = g.Count(r => r.Durum == Durum.Tamamlandi)
            })
            .ToListAsync();
        model.RandevuDagilimlari = randevuGruplari
            .Select(g =>
            {
                var ornek = new Randevu { RandevuIslem = g.Islem };
                return new RandevuDagilim
                {
                    IslemAdi = ornek.IslemAdi,
                    Renk = ornek.IslemRenk,
                    ToplamRandevu = g.Toplam,
                    TamamlananRandevu = g.Tamamlanan
                };
            })
            .OrderByDescending(r => r.ToplamRandevu)
            .ToList();

        var cinsiyetGruplari = await _db.Hastalar
            .GroupBy(h => h.HastaCinsiyet)
            .Select(g => new { Cinsiyet = g.Key, Sayi = g.Count() })
            .ToListAsync();
        model.CinsiyetDagilimlari = cinsiyetGruplari
            .Select(g => new CinsiyetDagilim
            {
                Cinsiyet = new Hasta { HastaCinsiyet = g.Cinsiyet }.CinsiyetAdi,
                HastaSayisi = g.Sayi
            })
            .ToList();

        model.SonEklenenHastalar = await _db.Hastalar
            .OrderByDescending(h => h.CreatedDate)
            .Take(5)
            .Select(h => new SonHasta
            {
                HastaId = h.HastaId,
                TamAd = h.HastaAd + " " + h.HastaSoyad,
                VerilenCihaz = h.VerilenCihaz,
                CreatedDate = h.CreatedDate
            })
            .ToListAsync();

        var yaklasanlar = await _db.Randevular
            .Include(r => r.Hasta)
            .Where(r => r.Durum == Durum.Beklemede && r.RandevuTarihi >= bugun)
            .OrderBy(r => r.RandevuTarihi).ThenBy(r => r.RandevuSaati)
            .Take(5)
            .ToListAsync();
        model.YaklasanRandevular = yaklasanlar
            .Select(r => new YaklasanRandevu
            {
                RandevuId = r.RandevuId,
                HastaTamAd = r.Hasta?.TamAd ?? "-",
                IslemAdi = r.IslemAdi,
                IslemRenk = r.IslemRenk,
                RandevuZamani = r.RandevuZamani
            })
            .ToList();

        return View(model);
    }

    // Hata sayfası giriş yapmamış kullanıcıya da gösterilebilmeli (aksi halde giriş sayfasına atılır)
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
