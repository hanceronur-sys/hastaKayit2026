using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

public class RandevuController : Controller
{
    private readonly HastaKayitDbContext _db;

    public RandevuController(HastaKayitDbContext db)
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
    //  YARDIMCI: filtre açılır listeleri (Index sayfası için)
    // ══════════════════════════════════════════════════════
    private void FiltreListeleriniHazirla(Durum? durum, RandevuIslem? islem)
    {
        ViewBag.Durumlar = new SelectList(SecimListeleri.Durumlar(), "Value", "Text", durum?.ToString());
        ViewBag.Islemler = new SelectList(SecimListeleri.RandevuIslemleri(), "Value", "Text", islem?.ToString());
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: ilişki ön kontrolü
    // ══════════════════════════════════════════════════════
    private async Task IliskiKontrolAsync(Randevu randevu)
    {
        bool hastaVar = await _db.Hastalar.AnyAsync(h => h.HastaId == randevu.HastaId);

        if (!hastaVar)
            ModelState.AddModelError(nameof(Randevu.HastaId), "Seçilen hasta bulunamadı.");
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: saat ve tarih aralığı kontrolü
    //  Formu atlayıp "25:00" veya "10.00:00:00" gibi bir saat gönderilirse
    //  RandevuZamani hesabı taşar / SQL "time" sütununa yazılamaz → önceden engelle.
    // ══════════════════════════════════════════════════════
    private bool ZamanGecerliMi(Randevu randevu)
    {
        bool gecerli = true;

        if (randevu.RandevuSaati < TimeSpan.Zero || randevu.RandevuSaati >= TimeSpan.FromDays(1))
        {
            ModelState.AddModelError(nameof(Randevu.RandevuSaati), "Geçerli bir saat girin (00:00 - 23:59).");
            gecerli = false;
        }

        if (randevu.RandevuTarihi.Date > DateTime.Today.AddYears(5))
        {
            ModelState.AddModelError(nameof(Randevu.RandevuTarihi), "Randevu en fazla 5 yıl sonrasına verilebilir.");
            gecerli = false;
        }

        return gecerli;
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: geçmiş tarih kontrolü
    // ══════════════════════════════════════════════════════
    private void GecmisTarihKontrol(Randevu randevu)
    {
        if (randevu.RandevuTarihi.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(Randevu.RandevuTarihi),
                "Geçmiş bir tarihe randevu verilemez.");
        }
        else if (randevu.RandevuZamani < DateTime.Now)
        {
            ModelState.AddModelError(nameof(Randevu.RandevuSaati),
                "Bugün için geçmiş bir saate randevu verilemez.");
        }
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: düzenleme formunda tarih kutusunun alt sınırı
    // ══════════════════════════════════════════════════════
    private static string MinTarih(DateTime kayitliTarih)
        => (kayitliTarih.Date < DateTime.Today ? kayitliTarih.Date : DateTime.Today).ToString("yyyy-MM-dd");

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: veritabanı hatasını kullanıcı diline çevir
    // ══════════════════════════════════════════════════════
    private void VeritabaniHatasiniIsle(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            ModelState.AddModelError(nameof(Randevu.HastaId),
                "Seçilen hasta artık mevcut değil. Lütfen listeden tekrar seçin.");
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
    private IQueryable<Randevu> FiltreliSorgu(string? arama, Durum? durum, RandevuIslem? islem, DateTime? tarih)
    {
        IQueryable<Randevu> sorgu = _db.Randevular
            .AsNoTracking()
            .Include(r => r.Hasta);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            string temizArama = arama.Trim();

            sorgu = sorgu.Where(r =>
                r.Hasta!.HastaAd.Contains(temizArama) ||
                r.Hasta!.HastaSoyad.Contains(temizArama) ||
                r.Hasta!.HastaTelefon.Contains(temizArama) ||
                (r.Aciklama != null && r.Aciklama.Contains(temizArama)));
        }

        if (durum.HasValue)
            sorgu = sorgu.Where(r => r.Durum == durum.Value);

        if (islem.HasValue)
            sorgu = sorgu.Where(r => r.RandevuIslem == islem.Value);

        // ⚠️ .Date ile karşılaştırıyoruz: tarih alanında saat 00:00 olmayabilir
        if (tarih.HasValue)
            sorgu = sorgu.Where(r => r.RandevuTarihi.Date == tarih.Value.Date);

        return sorgu;
    }

    // ══════════════════════════════════════════════════════
    //  1) LİSTELEME + ARAMA + FİLTRE + SAYFALAMA
    //  GET: /Randevu?arama=ahmet&durum=Beklemede&islem=Ayar&tarih=2026-12-01&sayfa=2
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index(
        string? arama,
        Durum? durum,
        RandevuIslem? islem,
        DateTime? tarih,
        int sayfa = 1)
    {
        IQueryable<Randevu> sorgu = FiltreliSorgu(arama, durum, islem, tarih);

        int toplamKayit = await sorgu.CountAsync();
        (sayfa, int toplamSayfa) = Sayfalama.Hesapla(sayfa, toplamKayit);

        var liste = await sorgu
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.RandevuSaati)
            .SayfayiAl(sayfa)
            .ToListAsync();

        ViewBag.Sayfa       = sayfa;
        ViewBag.ToplamSayfa = toplamSayfa;
        ViewBag.ToplamKayit = toplamKayit;

        ViewBag.Arama       = arama;
        ViewBag.SeciliDurum = durum?.ToString();
        ViewBag.SeciliIslem = islem?.ToString();
        // type="date" kutusu sadece yyyy-MM-dd biçimini anlar
        ViewBag.SeciliTarih = tarih?.ToString("yyyy-MM-dd");

        FiltreListeleriniHazirla(durum, islem);

        return View(liste);
    }

    // ══════════════════════════════════════════════════════
    //  2) YENİ KAYIT FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Create()
    {
        await HastaListesiniHazirlaAsync();

        return View(new Randevu
        {
            RandevuTarihi = DateTime.Today,
            RandevuSaati = new TimeSpan(9, 0, 0)
        });
    }

    // ══════════════════════════════════════════════════════
    //  3) YENİ KAYDI KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Randevu randevu)
    {
        await IliskiKontrolAsync(randevu);

        if (ZamanGecerliMi(randevu))
            GecmisTarihKontrol(randevu);

        if (!ModelState.IsValid)
        {
            await HastaListesiniHazirlaAsync(randevu.HastaId);
            return View(randevu);
        }

        randevu.RandevuId = 0;
        randevu.CreatedDate = DateTime.Now;
        randevu.UpdatedDate = null;
        randevu.AktifMi = true;

        try
        {
            _db.Randevular.Add(randevu);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            await HastaListesiniHazirlaAsync(randevu.HastaId);
            return View(randevu);
        }

        TempData["Basarili"] = $"{randevu.RandevuZamani:dd.MM.yyyy HH:mm} randevusu kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  4) DÜZENLEME FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Edit(long id)
    {
        var randevu = await _db.Randevular.FindAsync(id);

        if (randevu == null)
            return NotFound();

        await HastaListesiniHazirlaAsync(randevu.HastaId);
        ViewBag.MinTarih = MinTarih(randevu.RandevuTarihi);
        return View(randevu);
    }

    // ══════════════════════════════════════════════════════
    //  5) DÜZENLEMEYİ KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Randevu randevu)
    {
        var mevcut = await _db.Randevular.FindAsync(randevu.RandevuId);

        if (mevcut == null)
            return NotFound();

        await IliskiKontrolAsync(randevu);

        if (ZamanGecerliMi(randevu) && randevu.RandevuZamani != mevcut.RandevuZamani)
            GecmisTarihKontrol(randevu);

        ViewBag.MinTarih = MinTarih(mevcut.RandevuTarihi);

        if (!ModelState.IsValid)
        {
            await HastaListesiniHazirlaAsync(randevu.HastaId);
            return View(randevu);
        }

        mevcut.HastaId       = randevu.HastaId;
        mevcut.RandevuIslem  = randevu.RandevuIslem;
        mevcut.Durum         = randevu.Durum;
        mevcut.RandevuTarihi = randevu.RandevuTarihi;
        mevcut.RandevuSaati  = randevu.RandevuSaati;
        mevcut.Aciklama      = randevu.Aciklama;
        mevcut.UpdatedDate   = DateTime.Now;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            await HastaListesiniHazirlaAsync(randevu.HastaId);
            return View(randevu);
        }

        TempData["Basarili"] = $"{mevcut.RandevuZamani:dd.MM.yyyy HH:mm} randevusu güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  5b) HIZLI TAMAMLA
    //  POST: /Randevu/Tamamla/5
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(long id, string? donusUrl)
    {
        var randevu = await _db.Randevular
            .Include(r => r.Hasta)
            .FirstOrDefaultAsync(r => r.RandevuId == id);

        if (randevu == null)
            return NotFound();

        if (randevu.Durum != Durum.Tamamlandi)
        {
            randevu.Durum = Durum.Tamamlandi;
            randevu.UpdatedDate = DateTime.Now;
            await _db.SaveChangesAsync();
        }

        TempData["Basarili"] =
            $"{randevu.Hasta?.TamAd} — {randevu.RandevuZamani:dd.MM.yyyy HH:mm} randevusu tamamlandı olarak işaretlendi.";

        if (!string.IsNullOrEmpty(donusUrl) && Url.IsLocalUrl(donusUrl))
            return LocalRedirect(donusUrl);

        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  6) SİLME ONAY SAYFASI
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Delete(long id)
    {
        var randevu = await _db.Randevular
            .AsNoTracking()
            .Include(r => r.Hasta)
            .FirstOrDefaultAsync(r => r.RandevuId == id);

        if (randevu == null)
            return NotFound();

        return View(randevu);
    }

    // ══════════════════════════════════════════════════════
    //  7) SİLMEYİ ONAYLA (soft delete)
    // ══════════════════════════════════════════════════════
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var randevu = await _db.Randevular.FindAsync(id);

        if (randevu == null)
            return NotFound();

        randevu.AktifMi = false;
        randevu.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Basarili"] = "Randevu silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  8) DETAY
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Details(long id)
    {
        var randevu = await _db.Randevular
            .AsNoTracking()
            .Include(r => r.Hasta)
            .FirstOrDefaultAsync(r => r.RandevuId == id);

        if (randevu == null)
            return NotFound();

        return View(randevu);
    }

    // ══════════════════════════════════════════════════════
    //  9) CSV DIŞA AKTARMA
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> CsvIndir(string? arama, Durum? durum, RandevuIslem? islem, DateTime? tarih)
    {
        var liste = await FiltreliSorgu(arama, durum, islem, tarih)
            .OrderByDescending(r => r.RandevuTarihi)
            .ThenByDescending(r => r.RandevuSaati)
            .ToListAsync();

        var dosya = CsvYardimcisi.Olustur(liste,
            ("Tarih",       r => r.RandevuTarihi),
            ("Saat",        r => r.RandevuSaati),
            ("Hasta",       r => r.Hasta?.TamAd),
            ("Telefon",     r => r.Hasta?.HastaTelefon),
            ("İşlem",       r => r.IslemAdi),
            ("Durum",       r => r.DurumAdi),
            ("Açıklama",    r => r.Aciklama),
            ("Kayıt Tarihi", r => r.CreatedDate));

        return File(dosya, CsvYardimcisi.IcerikTuru, CsvYardimcisi.DosyaAdi("randevular"));
    }
}
