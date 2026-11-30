using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;
using hastaKayit2026.Models;

namespace hastaKayit2026.Controllers;

public class SatisController : Controller
{
    private readonly HastaKayitDbContext _db;

    public SatisController(HastaKayitDbContext db)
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
    private async Task StokListesiniHazirlaAsync(long? secili = null, long? ikinciSecili = null)
    {
        var stoklar = await _db.Stoklar
            .AsNoTracking()
            .Where(s => s.Durum == StokDurum.Stokta || s.StokId == secili || s.StokId == ikinciSecili)
            .OrderBy(s => s.MarkaAd)
            .ThenBy(s => s.ModelAd)
            .Select(s => new
            {
                s.StokId,
                Ad = s.MarkaAd + " " + s.ModelAd + " — " + s.SeriNumarasi
            })
            .ToListAsync();

        ViewBag.Stoklar = new SelectList(stoklar, "StokId", "Ad", secili);
        ViewBag.IkinciStoklar = new SelectList(stoklar, "StokId", "Ad", ikinciSecili);
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: filtre açılır listeleri (Index sayfası için)
    // ══════════════════════════════════════════════════════
    private void FiltreListeleriniHazirla(OdemeYontemi? odemeYontemi, CihazYon? cihazYon)
    {
        ViewBag.OdemeYontemleri = new SelectList(SecimListeleri.OdemeYontemleri(), "Value", "Text", odemeYontemi?.ToString());
        ViewBag.CihazYonleri = new SelectList(SecimListeleri.CihazYonleri(), "Value", "Text", cihazYon?.ToString());
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: form tekrar gösterilecekse listeleri hazırla
    // ══════════════════════════════════════════════════════
    private async Task FormuHazirlaAsync(Satis satis)
    {
        satis.Hesapla();
        await HastaListesiniHazirlaAsync(satis.HastaId);
        await StokListesiniHazirlaAsync(satis.StokId, satis.IkinciStokId);
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: ilişki ön kontrolü
    // ══════════════════════════════════════════════════════
    private async Task IliskiKontrolAsync(Satis satis, IEnumerable<long>? mevcutStokIdleri = null)
    {
        var mevcutlar = (mevcutStokIdleri ?? Enumerable.Empty<long>()).ToList();

        bool hastaVar = await _db.Hastalar.AnyAsync(h => h.HastaId == satis.HastaId);

        if (!hastaVar)
            ModelState.AddModelError(nameof(Satis.HastaId), "Seçilen hasta bulunamadı.");

        bool stokUygun = await _db.Stoklar.AnyAsync(s =>
            s.StokId == satis.StokId &&
            (s.Durum == StokDurum.Stokta || mevcutlar.Contains(s.StokId)));

        if (!stokUygun)
            ModelState.AddModelError(nameof(Satis.StokId),
                "Seçilen cihaz bulunamadı veya stokta değil.");

        // ⭐ Çift satışta ikinci (sol kulak) cihaz da stokta olmalı
        if (satis.CihazYon == CihazYon.Cift && satis.IkinciStokId.HasValue)
        {
            bool ikinciUygun = await _db.Stoklar.AnyAsync(s =>
                s.StokId == satis.IkinciStokId.Value &&
                (s.Durum == StokDurum.Stokta || mevcutlar.Contains(s.StokId)));

            if (!ikinciUygun)
                ModelState.AddModelError(nameof(Satis.IkinciStokId),
                    "Sol kulak için seçilen cihaz bulunamadı veya stokta değil.");
        }
    }

    // ══════════════════════════════════════════════════════
    //  YARDIMCI: cihazların durumunu topluca değiştir
    // ══════════════════════════════════════════════════════
    private async Task StokDurumuAyarlaAsync(IEnumerable<long> stokIdleri, StokDurum yeniDurum,
        StokDurum? sadeceBuDurumdaysa = null)
    {
        foreach (var id in stokIdleri.Distinct())
        {
            var stok = await _db.Stoklar.FindAsync(id);
            if (stok == null) continue;
            if (sadeceBuDurumdaysa.HasValue && stok.Durum != sadeceBuDurumdaysa.Value) continue;

            stok.Durum = yeniDurum;
            stok.UpdatedDate = DateTime.Now;
        }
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
    private IQueryable<Satis> FiltreliSorgu(string? arama, OdemeYontemi? odemeYontemi, CihazYon? cihazYon)
    {
        IQueryable<Satis> sorgu = _db.Satislar
            .AsNoTracking()
            .Include(s => s.Hasta)
            .Include(s => s.Stok)
            .Include(s => s.IkinciStok);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            string temizArama = arama.Trim();

            sorgu = sorgu.Where(s =>
                s.Hasta!.HastaAd.Contains(temizArama) ||
                s.Hasta!.HastaSoyad.Contains(temizArama) ||
                s.Stok!.MarkaAd.Contains(temizArama) ||
                s.Stok!.ModelAd.Contains(temizArama) ||
                s.Stok!.SeriNumarasi.Contains(temizArama) ||
                (s.IkinciStok != null && s.IkinciStok.SeriNumarasi.Contains(temizArama)) ||
                s.SigortaKurumAdi.Contains(temizArama));
        }

        if (odemeYontemi.HasValue)
        {
            sorgu = odemeYontemi.Value switch
            {
                OdemeYontemi.Nakit      => sorgu.Where(s => s.NakitTutar > 0 || s.OdemeYontemi == OdemeYontemi.Nakit),
                OdemeYontemi.KrediKarti => sorgu.Where(s => s.KrediKartiTutar > 0 || s.OdemeYontemi == OdemeYontemi.KrediKarti),
                OdemeYontemi.Hesap      => sorgu.Where(s => s.HesapTutar > 0 || s.OdemeYontemi == OdemeYontemi.Hesap),
                _                       => sorgu.Where(s => s.OdemeYontemi == odemeYontemi.Value)
            };
        }

        if (cihazYon.HasValue)
            sorgu = sorgu.Where(s => s.CihazYon == cihazYon.Value);

        return sorgu;
    }

    // ══════════════════════════════════════════════════════
    //  1) LİSTELEME + ARAMA + FİLTRE + SAYFALAMA
    //  GET: /Satis?arama=phonak&odemeYontemi=Nakit&cihazYon=Sag&sayfa=2
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Index(
        string? arama,
        OdemeYontemi? odemeYontemi,
        CihazYon? cihazYon,
        int sayfa = 1)
    {
        IQueryable<Satis> sorgu = FiltreliSorgu(arama, odemeYontemi, cihazYon);
        int toplamKayit = await sorgu.CountAsync();
        (sayfa, int toplamSayfa) = Sayfalama.Hesapla(sayfa, toplamKayit);

        // En yeni satış en üstte.
        var liste = await sorgu
            .OrderByDescending(s => s.SatisTarihi)
            .ThenByDescending(s => s.SatisId)
            .SayfayiAl(sayfa)
            .ToListAsync();

        ViewBag.Sayfa       = sayfa;
        ViewBag.ToplamSayfa = toplamSayfa;
        ViewBag.ToplamKayit = toplamKayit;

        ViewBag.Arama            = arama;
        ViewBag.SeciliOdeme      = odemeYontemi?.ToString();
        ViewBag.SeciliCihazYon   = cihazYon?.ToString();

        FiltreListeleriniHazirla(odemeYontemi, cihazYon);

        return View(liste);
    }

    // ══════════════════════════════════════════════════════
    //  2) YENİ KAYIT FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Create()
    {
        var satis = new Satis
        {
            SatisTarihi = DateTime.Today,
            TeslimTarihi = DateTime.Today
        };

        await FormuHazirlaAsync(satis);
        return View(satis);
    }

    // ══════════════════════════════════════════════════════
    //  3) YENİ KAYDI KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Satis satis)
    {
        // Tek taraflı satışta ikinci cihaz olmaz
        if (satis.CihazYon != CihazYon.Cift)
            satis.IkinciStokId = null;

        await IliskiKontrolAsync(satis);

        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(satis);
            return View(satis);
        }

        satis.SatisId = 0;
        satis.CreatedDate = DateTime.Now;
        satis.UpdatedDate = null;
        satis.AktifMi = true;

        await StokDurumuAyarlaAsync(satis.StokIdleri, StokDurum.Satildi);

        try
        {
            _db.Satislar.Add(satis);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            await FormuHazirlaAsync(satis);
            return View(satis);
        }

        TempData["Basarili"] = $"Satış kaydedildi. Toplam tutar: {satis.ToplamTutar:C2}";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  4) DÜZENLEME FORMU
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Edit(long id)
    {
        var satis = await _db.Satislar.FindAsync(id);

        if (satis == null)
            return NotFound();

        await FormuHazirlaAsync(satis);
        return View(satis);
    }

    // ══════════════════════════════════════════════════════
    //  5) DÜZENLEMEYİ KAYDET
    // ══════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Satis satis)
    {
        var mevcut = await _db.Satislar.FindAsync(satis.SatisId);

        if (mevcut == null)
            return NotFound();

        if (satis.CihazYon != CihazYon.Cift)
            satis.IkinciStokId = null;

        // Satışın kendi cihaz(lar)ı "Satıldı" olsa da geçerli say
        var eskiStokIdleri = mevcut.StokIdleri.ToList();
        await IliskiKontrolAsync(satis, eskiStokIdleri);

        if (!ModelState.IsValid)
        {
            await FormuHazirlaAsync(satis);
            return View(satis);
        }

        var yeniStokIdleri = satis.StokIdleri.ToList();
        await StokDurumuAyarlaAsync(eskiStokIdleri.Except(yeniStokIdleri), StokDurum.Stokta, StokDurum.Satildi);
        await StokDurumuAyarlaAsync(yeniStokIdleri.Except(eskiStokIdleri), StokDurum.Satildi);

        mevcut.HastaId         = satis.HastaId;
        mevcut.StokId          = satis.StokId;
        mevcut.IkinciStokId    = satis.IkinciStokId;
        mevcut.SatisTarihi     = satis.SatisTarihi;
        mevcut.CihazYon        = satis.CihazYon;
        mevcut.SigortaKurumAdi = satis.SigortaKurumAdi;
        // OdemeYontemi aktarılmıyor: Hesapla() tutarlardan belirliyor
        mevcut.NakitTutar      = satis.NakitTutar;
        mevcut.KrediKartiTutar = satis.KrediKartiTutar;
        mevcut.HesapTutar      = satis.HesapTutar;
        mevcut.SatisAdet       = satis.SatisAdet;
        mevcut.ListeFiyati     = satis.ListeFiyati;
        mevcut.SGKOdemesi      = satis.SGKOdemesi;
        mevcut.IndirimYuzde    = satis.IndirimYuzde;
        mevcut.TeslimTarihi    = satis.TeslimTarihi;
        mevcut.Icmal           = satis.Icmal;
        mevcut.UpdatedDate     = DateTime.Now;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            VeritabaniHatasiniIsle(ex);
            await FormuHazirlaAsync(satis);
            return View(satis);
        }

        TempData["Basarili"] = $"Satış güncellendi. Toplam tutar: {mevcut.ToplamTutar:C2}";
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  6) SİLME ONAY SAYFASI
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Delete(long id)
    {
        var satis = await _db.Satislar
            .AsNoTracking()
            .Include(s => s.Hasta)
            .Include(s => s.Stok)
            .Include(s => s.IkinciStok)
            .FirstOrDefaultAsync(s => s.SatisId == id);

        if (satis == null)
            return NotFound();

        return View(satis);
    }

    // ══════════════════════════════════════════════════════
    //  7) SİLMEYİ ONAYLA (soft delete)
    // ══════════════════════════════════════════════════════
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var satis = await _db.Satislar.FindAsync(id);

        if (satis == null)
            return NotFound();

        // ⭐ Çift satışta iki cihaz da stoğa döner
        int stogaAlinan = 0;
        foreach (var stokId in satis.StokIdleri.Distinct())
        {
            var stok = await _db.Stoklar.FindAsync(stokId);
            if (stok != null && stok.Durum == StokDurum.Satildi)
            {
                stok.Durum = StokDurum.Stokta;
                stok.UpdatedDate = DateTime.Now;
                stogaAlinan++;
            }
        }

        satis.AktifMi = false;
        satis.UpdatedDate = DateTime.Now;
        await _db.SaveChangesAsync();

        TempData["Basarili"] = stogaAlinan switch
        {
            0 => "Satış silindi.",
            1 => "Satış silindi, cihaz tekrar stoğa alındı.",
            _ => $"Satış silindi, {stogaAlinan} cihaz tekrar stoğa alındı."
        };
        return RedirectToAction(nameof(Index));
    }

    // ══════════════════════════════════════════════════════
    //  8) DETAY
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> Details(long id)
    {
        var satis = await _db.Satislar
            .AsNoTracking()
            .Include(s => s.Hasta)
            .Include(s => s.Stok)
            .Include(s => s.IkinciStok)
            .FirstOrDefaultAsync(s => s.SatisId == id);

        if (satis == null)
            return NotFound();

        return View(satis);
    }

    // ══════════════════════════════════════════════════════
    //  9) CSV DIŞA AKTARMA
    //  GET: /Satis/CsvIndir?arama=phonak&odemeYontemi=Nakit&cihazYon=Cift
    // ══════════════════════════════════════════════════════
    public async Task<IActionResult> CsvIndir(string? arama, OdemeYontemi? odemeYontemi, CihazYon? cihazYon)
    {
        var liste = await FiltreliSorgu(arama, odemeYontemi, cihazYon)
            .OrderByDescending(s => s.SatisTarihi)
            .ThenByDescending(s => s.SatisId)
            .ToListAsync();

        var dosya = CsvYardimcisi.Olustur(liste,
            ("Satış Tarihi",        s => s.SatisTarihi),
            ("Teslim Tarihi",       s => s.TeslimTarihi),
            ("Hasta",               s => s.Hasta?.TamAd),
            ("Hasta Telefon",       s => s.Hasta?.HastaTelefon),
            ("Cihaz Yönü",          s => s.CihazYonAdi),
            ("Adet",                s => s.SatisAdet),
            ("Cihaz",               s => s.Stok?.TamAd),
            ("Seri No",             s => s.Stok?.SeriNumarasi),
            ("Sol Kulak Cihazı",    s => s.IkinciStok?.TamAd),
            ("Sol Kulak Seri No",   s => s.IkinciStok?.SeriNumarasi),
            ("Sigorta Kurumu",      s => s.SigortaKurumAdi),
            ("Liste Fiyatı",        s => s.ListeFiyati),
            ("SGK Ödemesi",         s => s.SGKOdemesi),
            ("Satış Fiyatı",        s => s.SatisFiyati),
            ("İndirim (%)",         s => s.IndirimYuzde),
            ("İndirim (TL)",        s => s.IndirimTL),
            ("Toplam Tutar",        s => s.ToplamTutar),
            ("Ödeme Yöntemi",       s => s.OdemeYontemiAdi),
            ("Nakit",               s => s.NakitTutar),
            ("Kredi Kartı",         s => s.KrediKartiTutar),
            ("Hesap",               s => s.HesapTutar),
            ("İcmal",               s => s.Icmal));

        return File(dosya, CsvYardimcisi.IcerikTuru, CsvYardimcisi.DosyaAdi("satislar"));
    }
}
