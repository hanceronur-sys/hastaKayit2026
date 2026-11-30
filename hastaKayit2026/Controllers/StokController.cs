using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

public class StokController : Controller
{
    private readonly HastaKayitDbContext _db;

    public StokController(HastaKayitDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: seri numarası benzersizlik ön kontrolü
    // ══════════════════════════════════════════════════════
    private async Task BenzersizlikKontrolAsync(Stok stok, long guncellenenId = 0)
    {
        var cakisan = await _db.Stoklar
            .IgnoreQueryFilters()
            .Where(s => s.SeriNumarasi == stok.SeriNumarasi && s.StokId != guncellenenId)
            .Select(s => new { s.AktifMi })
            .FirstOrDefaultAsync();

        if (cakisan == null)
            return;

        ModelState.AddModelError(nameof(Stok.SeriNumarasi), cakisan.AktifMi
            ? "Bu seri numarası başka bir cihaza kayıtlı."
            : "Bu seri numarası silinmiş bir cihaz kaydında kullanılıyor.");
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: veritabanı hatasını kullanıcı diline çevir
    // ══════════════════════════════════════════════════════
    private void VeritabaniHatasiniIsle(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sqlEx &&
            (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            if (sqlEx.Message.Contains("SeriNumarasi"))
                ModelState.AddModelError(nameof(Stok.SeriNumarasi),
                    "Bu seri numarası başka bir cihaza kayıtlı.");
            else
                ModelState.AddModelError("", "Bu kayıt zaten mevcut.");
        }
        else
        {
            ModelState.AddModelError("",
                "Kayıt sırasında bir sorun oluştu. Lütfen tekrar deneyin.");
        }
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: stoktaki cihazlar + arama
    // ══════════════════════════════════════════════════════
    private IQueryable<Stok> FiltreliSorgu(string? arama)
    {
        IQueryable<Stok> sorgu = _db.Stoklar
            .AsNoTracking()
            .Where(s => s.Durum == StokDurum.Stokta);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            string temizArama = arama.Trim();

            sorgu = sorgu.Where(s =>
                s.MarkaAd.Contains(temizArama) ||
                s.ModelAd.Contains(temizArama) ||
                s.SeriNumarasi.Contains(temizArama) ||
                s.TedarikciAdi.Contains(temizArama));
        }

        return sorgu;
    }

    // ══════════════════════════════════════════════════════
    //  1) LİSTELEME
    //  GET: /Stok                                   → model bazında özet
    //  GET: /Stok?markaAd=Phonak&modelAd=Audéo...  → o modelin cihazları
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index(
        string? arama,
        string? markaAd,
        string? modelAd,
        int sayfa = 1)
    {
        // ── Model seçildiyse: o modelin cihazları (seri numaralarıyla) ──
        if (!string.IsNullOrWhiteSpace(markaAd) && !string.IsNullOrWhiteSpace(modelAd))
        {
            var cihazlar = await _db.Stoklar
                .AsNoTracking()
                // ⭐ Satılan cihazlar burada da listelenmez
                .Where(s => s.MarkaAd == markaAd && s.ModelAd == modelAd && s.Durum == StokDurum.Stokta)
                .OrderBy(s => s.SeriNumarasi)
                .ToListAsync();

            // Son cihaz da silindiyse bu model artık yok → model listesine dön
            if (cihazlar.Count == 0)
                return RedirectToAction(nameof(Index));

            ViewBag.MarkaAd  = markaAd;
            ViewBag.ModelAd  = modelAd;
            ViewBag.Cihazlar = cihazlar;

            return View(new List<StokModelOzeti>());
        }

        IQueryable<Stok> sorgu = FiltreliSorgu(arama);

        // ══════════════════════════════════════════════════
        //  GRUPLAMA
        // ══════════════════════════════════════════════════
        var gruplar = sorgu
            .GroupBy(s => new { s.MarkaAd, s.ModelAd })
            .Select(g => new StokModelOzeti
            {
                MarkaAd     = g.Key.MarkaAd,
                ModelAd     = g.Key.ModelAd,
                CihazSayisi = g.Count(),
                ToplamAdet  = g.Sum(s => s.CihazAdet)
            });


        int toplamKayit = await gruplar.CountAsync();
        (sayfa, int toplamSayfa) = Sayfalama.Hesapla(sayfa, toplamKayit);

        var liste = await gruplar
            .OrderBy(g => g.MarkaAd)
            .ThenBy(g => g.ModelAd)
            .SayfayiAl(sayfa)
            .ToListAsync();

        ViewBag.Sayfa       = sayfa;
        ViewBag.ToplamSayfa = toplamSayfa;
        ViewBag.ToplamKayit = toplamKayit;

        ViewBag.ToplamCihaz = await sorgu.SumAsync(s => s.CihazAdet);

        ViewBag.Arama       = arama;

        return View(liste);
    }

    // ══════════════════════════════════════════════════════
    //  2) YENİ KAYIT FORMU
    // ══════════════════════════════════════════════════════
    public IActionResult Create()
    {
        return View(new Stok());
    }

    // ══════════════════════════════════════════════════════
    //  3) YENİ KAYDI KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Stok stok)
    {
        // Önden kontrol — SQL hatası beklemeden düzgün mesaj göstermek için
        await BenzersizlikKontrolAsync(stok);

        if (!ModelState.IsValid)
            return View(stok);

        // Her seri numarası tek bir cihazdır; yeni cihaz her zaman stokta başlar
        stok.StokId      = 0;
        stok.CihazAdet   = 1;
        stok.Durum       = StokDurum.Stokta;
        stok.CreatedDate = DateTime.Now;
        stok.UpdatedDate = null;
        stok.AktifMi     = true;

        try
        {
            _db.Stoklar.Add(stok);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            return View(stok);
        }

        TempData["Basarili"] = $"{stok.TamAd} ({stok.SeriNumarasi}) stoğa eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  4) DÜZENLEME FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Edit(long id)
    {
        var stok = await _db.Stoklar.FindAsync(id);

        if (stok == null)
            return NotFound();

        return View(stok);
    }

    // ══════════════════════════════════════════════════════
    //  5) DÜZENLEMEYİ KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Stok stok)
    {
        await BenzersizlikKontrolAsync(stok, stok.StokId);

        if (!ModelState.IsValid)
            return View(stok);

        var mevcut = await _db.Stoklar.FindAsync(stok.StokId);

        if (mevcut == null)
            return NotFound();

        mevcut.MarkaAd      = stok.MarkaAd;
        mevcut.ModelAd      = stok.ModelAd;
        mevcut.SeriNumarasi = stok.SeriNumarasi;
        mevcut.CihazAdet    = 1; // her seri numarası tek cihaz
        mevcut.TedarikciAdi = stok.TedarikciAdi;
        mevcut.Durum        = stok.Durum;
        mevcut.UpdatedDate  = DateTime.Now;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            return View(stok);
        }

        TempData["Basarili"] = $"{mevcut.TamAd} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  6) SİLME ONAY SAYFASI
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Delete(long id)
    {
        var stok = await _db.Stoklar
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StokId == id);

        if (stok == null)
            return NotFound();

        return View(stok);
    }

    // ══════════════════════════════════════════════════════
    //  7) SİLMEYİ ONAYLA (soft delete)
    // ══════════════════════════════════════════════════════
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var stok = await _db.Stoklar.FindAsync(id);

        if (stok == null)
            return NotFound();

        if (await _db.Satislar.AnyAsync(s => s.StokId == id || s.IkinciStokId == id))
        {
            TempData["Hata"] = $"{stok.TamAd} silinemedi: bu cihaza ait satış kaydı var. Önce satışı silin.";
            return RedirectToAction(nameof(Index));
        }

        stok.AktifMi = false;
        stok.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Basarili"] = $"{stok.TamAd} ({stok.SeriNumarasi}) silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  8) DETAY
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Details(long id)
    {
        var stok = await _db.Stoklar
            .AsNoTracking()
            .Include(s => s.Satislar)
                .ThenInclude(sa => sa.Hasta)
            .Include(s => s.IkinciSatislar)
                .ThenInclude(sa => sa.Hasta)
            .FirstOrDefaultAsync(s => s.StokId == id);

        if (stok == null)
            return NotFound();

        return View(stok);
    }

    // ══════════════════════════════════════════════════════
    //  9) CSV DIŞA AKTARMA
    //  GET: /Stok/CsvIndir?arama=phonak
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> CsvIndir(string? arama)
    {
        var liste = await FiltreliSorgu(arama)
            .OrderBy(s => s.MarkaAd)
            .ThenBy(s => s.ModelAd)
            .ThenBy(s => s.SeriNumarasi)
            .ToListAsync();

        var dosya = CsvYardimcisi.Olustur(liste,
            ("Marka",           s => s.MarkaAd),
            ("Model",           s => s.ModelAd),
            ("Seri Numarası",   s => s.SeriNumarasi),
            ("Adet",            s => s.CihazAdet),
            ("Tedarikçi",       s => s.TedarikciAdi),
            ("Durum",           s => s.DurumAdi),
            ("Kayıt Tarihi",    s => s.CreatedDate),
            ("Son Güncelleme",  s => s.UpdatedDate));

        return File(dosya, CsvYardimcisi.IcerikTuru, CsvYardimcisi.DosyaAdi("stok"));
    }
}
