using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

public class HastaController : Controller
{
    private readonly HastaKayitDbContext _db;

    public HastaController(HastaKayitDbContext db)
    {
        _db = db;
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: filtre açılır listeleri (Index sayfası için)
    // ══════════════════════════════════════════════════════
    private void FiltreListeleriniHazirla(Durum? durum, HastaIslem? islem)
    {
        ViewBag.Durumlar = new SelectList(SecimListeleri.Durumlar(), "Value", "Text", durum?.ToString());
        ViewBag.Islemler = new SelectList(SecimListeleri.HastaIslemleri(), "Value", "Text", islem?.ToString());
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: doğum tarihi + benzersizlik ön kontrolü
    // ══════════════════════════════════════════════════════
    private async Task BenzersizlikKontrolAsync(Hasta hasta, long guncellenenId = 0)
    {
        // Doğum tarihi makul aralıkta olmalı (01.01.0001 veya gelecek tarih kabul edilmez)
        if (hasta.HastaDogumTarihi.Date < new DateTime(1900, 1, 1) || hasta.HastaDogumTarihi.Date > DateTime.Today)
            ModelState.AddModelError(nameof(Hasta.HastaDogumTarihi),
                "Geçerli bir doğum tarihi girin (1900 ile bugün arası).");

        if (!string.IsNullOrWhiteSpace(hasta.HastaEposta))
        {
            bool epostaVar = await _db.Hastalar
                .AnyAsync(h => h.HastaEposta == hasta.HastaEposta
                            && h.HastaId != guncellenenId);

            if (epostaVar)
                ModelState.AddModelError(nameof(Hasta.HastaEposta),
                    "Bu e-posta adresi başka bir hastaya kayıtlı.");
        }

        bool tcVar = await _db.Hastalar
            .AnyAsync(h => h.HastaTc == hasta.HastaTc
                        && h.HastaId != guncellenenId);

        if (tcVar)
            ModelState.AddModelError(nameof(Hasta.HastaTc),
                "Bu TC kimlik numarası başka bir hastaya kayıtlı.");
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: veritabanı hatasını kullanıcı diline çevir
    // ══════════════════════════════════════════════════════
    private void VeritabaniHatasiniIsle(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sqlEx &&
            (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            string mesaj = sqlEx.Message;

            if (mesaj.Contains("HastaEposta"))
                ModelState.AddModelError(nameof(Hasta.HastaEposta),
                    "Bu e-posta adresi başka bir hastaya kayıtlı.");
            else if (mesaj.Contains("HastaTc"))
                ModelState.AddModelError(nameof(Hasta.HastaTc),
                    "Bu TC kimlik numarası başka bir hastaya kayıtlı.");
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
    //  YARDIMCI: arama + filtre sorgusu
    // ══════════════════════════════════════════════════════
    private IQueryable<Hasta> FiltreliSorgu(string? arama, Durum? durum, HastaIslem? islem)
    {
        IQueryable<Hasta> sorgu = _db.Hastalar.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            string temizArama = arama.Trim();

            // Ad, soyad, telefon, e-posta veya TC içinde ara
            sorgu = sorgu.Where(h =>
                h.HastaAd.Contains(temizArama) ||
                h.HastaSoyad.Contains(temizArama) ||
                h.HastaTelefon.Contains(temizArama) ||
                (h.HastaEposta != null && h.HastaEposta.Contains(temizArama)) ||
                h.HastaTc.Contains(temizArama));
        }

        if (durum.HasValue)
            sorgu = sorgu.Where(h => h.Durum == durum.Value);

        if (islem.HasValue)
            sorgu = sorgu.Where(h => h.HastaIslem == islem.Value);

        return sorgu;
    }

    // ══════════════════════════════════════════════════════
    //  1) LİSTELEME + ARAMA + FİLTRE + SAYFALAMA
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index(
        string? arama,
        Durum? durum,
        HastaIslem? islem,
        int sayfa = 1)
    {
        // ══════════════════════════════════════════════════
        //  1) SORGUYU PARÇA PARÇA KUR
        // ══════════════════════════════════════════════════
        IQueryable<Hasta> sorgu = FiltreliSorgu(arama, durum, islem);

        // ══════════════════════════════════════════════════
        //  2) TOPLAM KAYIT SAYISI
        // ══════════════════════════════════════════════════
        int toplamKayit = await sorgu.CountAsync();
        (sayfa, int toplamSayfa) = Sayfalama.Hesapla(sayfa, toplamKayit);

        // ══════════════════════════════════════════════════
        //  3) SAYFAYI GETİR
        // ══════════════════════════════════════════════════
        var liste = await sorgu
            .OrderBy(h => h.HastaAd)
            .ThenBy(h => h.HastaSoyad)
            .SayfayiAl(sayfa)
            .ToListAsync();

        // ══════════════════════════════════════════════════
        //  4) SAYFALAMA BİLGİLERİ
        // ══════════════════════════════════════════════════
        ViewBag.Sayfa = sayfa;
        ViewBag.ToplamSayfa = toplamSayfa;
        ViewBag.ToplamKayit = toplamKayit;

        ViewBag.Arama = arama;
        ViewBag.SeciliDurum = durum?.ToString();
        ViewBag.SeciliIslem = islem?.ToString();

        FiltreListeleriniHazirla(durum, islem);

        return View(liste);
    }

    // ══════════════════════════════════════════════════════
    //  2) YENİ KAYIT FORMU
    // ══════════════════════════════════════════════════════
    public IActionResult Create()
    {
        return View();
    }

    // ══════════════════════════════════════════════════════
    //  3) YENİ KAYDI KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hasta hasta)
    {
        await BenzersizlikKontrolAsync(hasta);

        if (!ModelState.IsValid)
            return View(hasta);

        hasta.HastaId = 0;   // kimlik numarasını veritabanı verir, formdan gelen değer yok sayılır
        hasta.CreatedDate = DateTime.Now;
        hasta.UpdatedDate = null;
        hasta.AktifMi = true;
        hasta.SatisFiyati = null;

        try
        {
            _db.Hastalar.Add(hasta);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            return View(hasta);
        }

        TempData["Basarili"] = $"{hasta.TamAd} kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  4) DÜZENLEME FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Edit(long id)
    {
        var hasta = await _db.Hastalar.FindAsync(id);

        if (hasta == null)
            return NotFound();

        return View(hasta);
    }

    // ══════════════════════════════════════════════════════
    //  5) DÜZENLEMEYİ KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Hasta hasta)
    {
        // ⭐ Kendi kaydını çakışma sayma
        await BenzersizlikKontrolAsync(hasta, hasta.HastaId);

        if (!ModelState.IsValid)
            return View(hasta);

        var mevcut = await _db.Hastalar.FindAsync(hasta.HastaId);

        if (mevcut == null)
            return NotFound();

        mevcut.HastaAd = hasta.HastaAd;
        mevcut.HastaSoyad = hasta.HastaSoyad;
        mevcut.HastaDogumTarihi = hasta.HastaDogumTarihi;
        mevcut.HastaCinsiyet = hasta.HastaCinsiyet;
        mevcut.HastaIslem = hasta.HastaIslem;
        mevcut.Durum = hasta.Durum;
        mevcut.HastaAdres = hasta.HastaAdres;
        mevcut.HastaTelefon = hasta.HastaTelefon;
        mevcut.HastaEposta = hasta.HastaEposta;
        mevcut.HastaTc = hasta.HastaTc;
        mevcut.VerilenCihaz = hasta.VerilenCihaz;
        // SatisFiyati aktarılmıyor: formda yok, kayıtlı değer korunur.
        mevcut.BizeNasilUlastiniz = hasta.BizeNasilUlastiniz;
        mevcut.Aciklama = hasta.Aciklama;
        mevcut.UpdatedDate = DateTime.Now;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            return View(hasta);
        }

        TempData["Basarili"] = $"{mevcut.TamAd} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  6) SİLME ONAY SAYFASI
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Delete(long id)
    {
        var hasta = await _db.Hastalar
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.HastaId == id);

        if (hasta == null)
            return NotFound();

        return View(hasta);
    }

    // ══════════════════════════════════════════════════════
    //  7) SİLMEYİ ONAYLA (soft delete)
    // ══════════════════════════════════════════════════════
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var hasta = await _db.Hastalar.FindAsync(id);

        if (hasta == null)
            return NotFound();

        bool bagliKayitVar =
            await _db.Satislar.AnyAsync(s => s.HastaId == id) ||
            await _db.Randevular.AnyAsync(r => r.HastaId == id) ||
            await _db.TamirBakimlar.AnyAsync(t => t.HastaId == id);

        if (bagliKayitVar)
        {
            // "Hata" anahtarını _Layout.cshtml gösteriyor
            TempData["Hata"] = $"{hasta.TamAd} silinemedi: hastaya ait satış, randevu veya tamir kaydı var. Önce onları silin.";
            return RedirectToAction(nameof(Index));
        }

        hasta.AktifMi = false;
        hasta.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Basarili"] = $"{hasta.TamAd} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  8) DETAY
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Details(long id)
    {
        var hasta = await _db.Hastalar
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.HastaId == id);

        if (hasta == null)
            return NotFound();

        return View(hasta);
    }

    // ══════════════════════════════════════════════════════
    //  9) CSV DIŞA AKTARMA
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> CsvIndir(string? arama, Durum? durum, HastaIslem? islem)
    {
        var liste = await FiltreliSorgu(arama, durum, islem)
            .OrderBy(h => h.HastaAd)
            .ThenBy(h => h.HastaSoyad)
            .ToListAsync();

        // ⭐ IslemAdi / DurumAdi / CinsiyetAdi [NotMapped] — ToListAsync'ten SONRA kullanılabilir
        var dosya = CsvYardimcisi.Olustur(liste,
            ("Ad", h => h.HastaAd),
            ("Soyad", h => h.HastaSoyad),
            ("TC Kimlik No", h => h.HastaTc),
            ("Doğum Tarihi", h => h.HastaDogumTarihi),
            ("Cinsiyet", h => h.CinsiyetAdi),
            ("Telefon", h => h.HastaTelefon),
            ("E-posta", h => h.HastaEposta),
            ("Adres", h => h.HastaAdres),
            ("İşlem", h => h.IslemAdi),
            ("Durum", h => h.DurumAdi),
            ("Verilen Cihaz", h => h.VerilenCihaz),
            ("Satış Fiyatı", h => h.SatisFiyati),
            ("Bize Nasıl Ulaştı", h => h.BizeNasilUlastiniz),
            ("Açıklama", h => h.Aciklama),
            ("Kayıt Tarihi", h => h.CreatedDate));

        return File(dosya, CsvYardimcisi.IcerikTuru, CsvYardimcisi.DosyaAdi("hastalar"));
    }
}
