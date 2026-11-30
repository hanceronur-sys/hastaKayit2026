using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

public class TamirBakimController : Controller
{
    private readonly HastaKayitDbContext _db;

    public TamirBakimController(HastaKayitDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: hasta açılır listesi
    // ══════════════════════════════════════════════════════
    private async Task HastaListesiniHazirlaAsync(long? secili = null)
    {
        var hastalar = await _db.Hastalar
            .AsNoTracking()
            .OrderBy(h => h.HastaAd)
            .ThenBy(h => h.HastaSoyad)
            .Select(h => new
            {
                h.HastaId,
                Ad = h.HastaAd + " " + h.HastaSoyad + " (" + h.HastaTelefon + ")"
            })
            .ToListAsync();

        ViewBag.Hastalar = new SelectList(hastalar, "HastaId", "Ad", secili);
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: stok açılır listesi
    // ══════════════════════════════════════════════════════
    private async Task StokListesiniHazirlaAsync(long? secili = null)
    {
        var stoklar = await _db.Stoklar
            .AsNoTracking()
            .OrderBy(s => s.MarkaAd)
            .ThenBy(s => s.ModelAd)
            .Select(s => new { s.StokId, s.MarkaAd, s.ModelAd, s.SeriNumarasi })
            .ToListAsync();

        ViewBag.Stoklar = new SelectList(
            stoklar.Select(s => new { s.StokId, Ad = s.MarkaAd + " " + s.ModelAd + " — " + s.SeriNumarasi }),
            "StokId", "Ad", secili);

        ViewBag.StokBilgileri = stoklar.ToDictionary(
            s => s.StokId.ToString(),
            s => new { marka = s.MarkaAd, model = s.ModelAd, seri = s.SeriNumarasi });
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: form tekrar gösterilecekse listeleri hazırla
    // ══════════════════════════════════════════════════════
    private async Task FormuHazirlaAsync(TamirBakim tamir)
    {
        await HastaListesiniHazirlaAsync(tamir.HastaId);
        await StokListesiniHazirlaAsync(tamir.StokId);
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: filtre açılır listesi (Index sayfası için)
    // ══════════════════════════════════════════════════════
    private void FiltreListeleriniHazirla(Durum? durum)
    {
        ViewBag.Durumlar = new SelectList(SecimListeleri.Durumlar(), "Value", "Text", durum?.ToString());
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: ilişki ön kontrolü + stoktan cihaz bilgisi
    // ══════════════════════════════════════════════════════
    private async Task IliskiKontrolAsync(TamirBakim tamir)
    {
        await HastaKontrolAsync(tamir);

        if (!tamir.StokId.HasValue)
            return;

        var stok = await _db.Stoklar
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StokId == tamir.StokId.Value);

        if (stok == null)
        {
            ModelState.AddModelError(nameof(TamirBakim.StokId), "Seçilen cihaz bulunamadı.");
            return;
        }

        tamir.MarkaAd      = stok.MarkaAd;
        tamir.ModelAd      = stok.ModelAd;
        tamir.SeriNumarasi = stok.SeriNumarasi;

        ModelState.Remove(nameof(TamirBakim.MarkaAd));
        ModelState.Remove(nameof(TamirBakim.ModelAd));
        ModelState.Remove(nameof(TamirBakim.SeriNumarasi));
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: hasta kontrolü (kayıtlı ya da dışarıdan)
    // ══════════════════════════════════════════════════════
    private async Task HastaKontrolAsync(TamirBakim tamir)
    {
        if (tamir.DisaridanMi)
        {
            tamir.HastaId = null;
            ModelState.Remove(nameof(TamirBakim.HastaId));

            tamir.DisHastaAdSoyad = tamir.DisHastaAdSoyad?.Trim();
            tamir.DisHastaTelefon = tamir.DisHastaTelefon?.Trim();

            if (string.IsNullOrWhiteSpace(tamir.DisHastaAdSoyad))
                ModelState.AddModelError(nameof(TamirBakim.DisHastaAdSoyad), "Hastanın adını ve soyadını yazın.");

            if (string.IsNullOrWhiteSpace(tamir.DisHastaTelefon))
                ModelState.AddModelError(nameof(TamirBakim.DisHastaTelefon), "Hastanın telefonunu yazın.");

            return;
        }

        tamir.DisHastaAdSoyad = null;
        tamir.DisHastaTelefon = null;
        ModelState.Remove(nameof(TamirBakim.DisHastaAdSoyad));
        ModelState.Remove(nameof(TamirBakim.DisHastaTelefon));

        if (!tamir.HastaId.HasValue)
        {
            ModelState.AddModelError(nameof(TamirBakim.HastaId), "Hasta seçmelisiniz.");
            return;
        }

        bool hastaVar = await _db.Hastalar.AnyAsync(h => h.HastaId == tamir.HastaId.Value);

        if (!hastaVar)
            ModelState.AddModelError(nameof(TamirBakim.HastaId), "Seçilen hasta bulunamadı.");
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: veritabanı hatasını kullanıcı diline çevir
    // ══════════════════════════════════════════════════════
    private void VeritabaniHatasiniIsle(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            ModelState.AddModelError("",
                "Seçilen hasta veya cihaz artık mevcut değil. Lütfen tekrar seçin.");
        }
        else
        {
            ModelState.AddModelError("",
                "Kayıt sırasında bir sorun oluştu. Lütfen tekrar deneyin.");
        }
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: arama + filtre sorgusu
    // ══════════════════════════════════════════════════════
    private IQueryable<TamirBakim> FiltreliSorgu(string? arama, Durum? durum)
    {
        IQueryable<TamirBakim> sorgu = _db.TamirBakimlar
            .AsNoTracking()
            .Include(t => t.Hasta)
            .Include(t => t.Stok);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            string temizArama = arama.Trim();

            sorgu = sorgu.Where(t =>
                t.Hasta!.HastaAd.Contains(temizArama) ||
                t.Hasta!.HastaSoyad.Contains(temizArama) ||
                t.DisHastaAdSoyad!.Contains(temizArama) ||
                t.DisHastaTelefon!.Contains(temizArama) ||
                t.MarkaAd.Contains(temizArama) ||
                t.ModelAd.Contains(temizArama) ||
                t.SeriNumarasi.Contains(temizArama) ||
                t.ServisFirmasi.Contains(temizArama));
        }

        if (durum.HasValue)
            sorgu = sorgu.Where(t => t.Durum == durum.Value);

        return sorgu;
    }

    // ══════════════════════════════════════════════════════
    //  1) LİSTELEME + ARAMA + FİLTRE + SAYFALAMA
    //  GET: /TamirBakim?arama=phonak&durum=DevamEdiyor&sayfa=2
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index(
        string? arama,
        Durum? durum,
        int sayfa = 1)
    {
        IQueryable<TamirBakim> sorgu = FiltreliSorgu(arama, durum);

        int toplamKayit = await sorgu.CountAsync();
        (sayfa, int toplamSayfa) = Sayfalama.Hesapla(sayfa, toplamKayit);

        // En yeni kayıt en üstte.
        var liste = await sorgu
            .OrderByDescending(t => t.CreatedDate)
            .ThenByDescending(t => t.TamirBakimId)
            .SayfayiAl(sayfa)
            .ToListAsync();

        ViewBag.Sayfa       = sayfa;
        ViewBag.ToplamSayfa = toplamSayfa;
        ViewBag.ToplamKayit = toplamKayit;

        ViewBag.Arama       = arama;
        ViewBag.SeciliDurum = durum?.ToString();

        FiltreListeleriniHazirla(durum);

        return View(liste);
    }

    // ══════════════════════════════════════════════════════
    //  2) YENİ KAYIT FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Create()
    {
        var tamir = new TamirBakim();

        await FormuHazirlaAsync(tamir);
        return View(tamir);
    }

    // ══════════════════════════════════════════════════════
    //  3) YENİ KAYDI KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TamirBakim tamir)
    {
        await IliskiKontrolAsync(tamir);

        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(tamir);
            return View(tamir);
        }

        tamir.TamirBakimId = 0;
        tamir.CreatedDate = DateTime.Now;
        tamir.UpdatedDate = null;
        tamir.AktifMi = true;

        try
        {
            _db.TamirBakimlar.Add(tamir);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            await FormuHazirlaAsync(tamir);
            return View(tamir);
        }

        TempData["Basarili"] = $"{tamir.CihazAdi} için tamir bakım kaydı açıldı.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  4) DÜZENLEME FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Edit(long id)
    {
        var tamir = await _db.TamirBakimlar.FindAsync(id);

        if (tamir == null)
            return NotFound();

        tamir.DisaridanMi = tamir.DisHastaMi;

        await FormuHazirlaAsync(tamir);
        return View(tamir);
    }

    // ══════════════════════════════════════════════════════
    //  5) DÜZENLEMEYİ KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TamirBakim tamir)
    {
        await IliskiKontrolAsync(tamir);

        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(tamir);
            return View(tamir);
        }

        var mevcut = await _db.TamirBakimlar.FindAsync(tamir.TamirBakimId);

        if (mevcut == null)
            return NotFound();

        mevcut.HastaId          = tamir.HastaId;
        mevcut.DisHastaAdSoyad  = tamir.DisHastaAdSoyad;
        mevcut.DisHastaTelefon  = tamir.DisHastaTelefon;
        mevcut.StokId           = tamir.StokId;
        mevcut.MarkaAd          = tamir.MarkaAd;
        mevcut.ModelAd          = tamir.ModelAd;
        mevcut.SeriNumarasi     = tamir.SeriNumarasi;
        mevcut.ServisFirmasi    = tamir.ServisFirmasi;
        mevcut.Durum            = tamir.Durum;
        mevcut.TamirBakimIslemi = tamir.TamirBakimIslemi;
        mevcut.TamirBakimFiyati = tamir.TamirBakimFiyati;
        mevcut.YapilanIslem     = tamir.YapilanIslem;
        mevcut.ArizaAciklamasi  = tamir.ArizaAciklamasi;
        mevcut.UpdatedDate      = DateTime.Now;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            await FormuHazirlaAsync(tamir);
            return View(tamir);
        }

        TempData["Basarili"] = $"{mevcut.CihazAdi} tamir bakım kaydı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  6) SİLME ONAY SAYFASI
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Delete(long id)
    {
        var tamir = await _db.TamirBakimlar
            .AsNoTracking()
            .Include(t => t.Hasta)
            .FirstOrDefaultAsync(t => t.TamirBakimId == id);

        if (tamir == null)
            return NotFound();

        return View(tamir);
    }

    // ══════════════════════════════════════════════════════
    //  7) SİLMEYİ ONAYLA (soft delete)
    // ══════════════════════════════════════════════════════
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var tamir = await _db.TamirBakimlar.FindAsync(id);

        if (tamir == null)
            return NotFound();

        tamir.AktifMi = false;
        tamir.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Basarili"] = $"{tamir.CihazAdi} tamir bakım kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  8) DETAY
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Details(long id)
    {
        var tamir = await _db.TamirBakimlar
            .AsNoTracking()
            .Include(t => t.Hasta)
            .Include(t => t.Stok)
            .FirstOrDefaultAsync(t => t.TamirBakimId == id);

        if (tamir == null)
            return NotFound();

        return View(tamir);
    }

    // ══════════════════════════════════════════════════════
    //  9) CSV DIŞA AKTARMA
    //  GET: /TamirBakim/CsvIndir?arama=phonak&durum=DevamEdiyor
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> CsvIndir(string? arama, Durum? durum)
    {
        var liste = await FiltreliSorgu(arama, durum)
            .OrderByDescending(t => t.CreatedDate)
            .ThenByDescending(t => t.TamirBakimId)
            .ToListAsync();

        var dosya = CsvYardimcisi.Olustur(liste,
            ("Kayıt Tarihi",        t => t.CreatedDate),
            ("Hasta",               t => t.HastaGorunenAd),
            ("Telefon",             t => t.HastaGorunenTelefon),
            ("Hasta Türü",          t => t.DisHastaMi ? "Dışarıdan" : "Kayıtlı"),
            ("Marka",               t => t.MarkaAd),
            ("Model",               t => t.ModelAd),
            ("Seri Numarası",       t => t.SeriNumarasi),
            ("Servis Firması",      t => t.ServisFirmasi),
            ("Durum",               t => t.DurumAdi),
            ("Arıza Açıklaması",    t => t.ArizaAciklamasi),
            ("Tamir Bakım İşlemi",  t => t.TamirBakimIslemi),
            ("Yapılan İşlem",       t => t.YapilanIslem),
            ("Fiyat",               t => t.TamirBakimFiyati),
            ("Son Güncelleme",      t => t.UpdatedDate));

        return File(dosya, CsvYardimcisi.IcerikTuru, CsvYardimcisi.DosyaAdi("tamir-bakim"));
    }
}
