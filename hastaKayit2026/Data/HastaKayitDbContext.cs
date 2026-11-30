using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Models;

namespace hastaKayit2026.Data;

public class HastaKayitDbContext : DbContext
{
    // ══════════════════════════════════════════════════════
    //  YAPICI METOT
    // ══════════════════════════════════════════════════════
    public HastaKayitDbContext(DbContextOptions<HastaKayitDbContext> options)
        : base(options)
    {
    }

    // ══════════════════════════════════════════════════════
    //  TABLOLAR — her DbSet bir tabloya karşılık gelir.
    // ══════════════════════════════════════════════════════
    public DbSet<Hasta> Hastalar { get; set; }
    public DbSet<Stok> Stoklar { get; set; }
    public DbSet<Satis> Satislar { get; set; }
    public DbSet<TamirBakim> TamirBakimlar { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }

    // ══════════════════════════════════════════════════════
    //  KAYDETMEDEN ÖNCE OTOMATİK İŞLEMLER
    // ══════════════════════════════════════════════════════
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        KaydetmedenOnce();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        KaydetmedenOnce();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void KaydetmedenOnce()
    {
        foreach (var kayit in ChangeTracker.Entries<Satis>())
        {
            if (kayit.State is EntityState.Added or EntityState.Modified)
            {
                kayit.Entity.Hesapla();
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── BENZERSİZLİK İNDEKSLERİ ──────────────────────────

        // TC: aktif hastalar arasında benzersiz
        modelBuilder.Entity<Hasta>()
            .HasIndex(h => h.HastaTc)
            .IsUnique()
            .HasFilter("[AktifMi] = 1");

        // E-posta isteğe bağlı: sadece DOLU ve AKTİF olanlar benzersiz olmalı.
        modelBuilder.Entity<Hasta>()
            .HasIndex(h => h.HastaEposta)
            .IsUnique()
            .HasFilter("[HastaEposta] IS NOT NULL AND [AktifMi] = 1");

        modelBuilder.Entity<Stok>()
            .HasIndex(s => s.SeriNumarasi)
            .IsUnique();

        modelBuilder.Entity<Kullanici>()
            .HasIndex(k => k.KullaniciAdi)
            .IsUnique();

        // ── ENUM ALANLARI ────────────────────────────────────

        // Sayısal olarak kaydedilecek enum
        modelBuilder.Entity<Satis>()
            .Property(s => s.OdemeYontemi)
            .HasConversion<int>();

        // Metin olarak kaydedilecek enumlar
        // HasMaxLength: aksi halde sütun nvarchar(max) olur (gereksiz büyük, indekslenemez).
        modelBuilder.Entity<Hasta>()
            .Property(h => h.HastaIslem)
            .HasConversion<string>()
            .HasMaxLength(30);

        modelBuilder.Entity<Hasta>()
            .Property(h => h.Durum)
            .HasConversion<string>()
            .HasMaxLength(30);

        modelBuilder.Entity<Hasta>()
            .Property(h => h.HastaCinsiyet)
            .HasConversion<string>()
            .HasMaxLength(10);

        modelBuilder.Entity<Stok>()
            .Property(s => s.Durum)
            .HasConversion<string>()
            .HasMaxLength(30);

        modelBuilder.Entity<Satis>()
            .Property(s => s.CihazYon)
            .HasConversion<string>()
            .HasMaxLength(10);

        modelBuilder.Entity<TamirBakim>()
            .Property(t => t.Durum)
            .HasConversion<string>()
            .HasMaxLength(30);

        modelBuilder.Entity<Randevu>()
            .Property(r => r.RandevuIslem)
            .HasConversion<string>()
            .HasMaxLength(30);

        modelBuilder.Entity<Randevu>()
            .Property(r => r.Durum)
            .HasConversion<string>()
            .HasMaxLength(30);

        // ── SİLME DAVRANIŞI ──────────────────────────────────

        // SATIŞ - HASTA İLİŞKİSİ
        modelBuilder.Entity<Satis>()
            .HasOne(s => s.Hasta)
            .WithMany(h => h.Satislar)
            .HasForeignKey(s => s.HastaId)
            .OnDelete(DeleteBehavior.Restrict);

        // SATIŞ - STOK İLİŞKİSİ
        modelBuilder.Entity<Satis>()
            .HasOne(s => s.Stok)
            .WithMany(st => st.Satislar)
            .HasForeignKey(s => s.StokId)
            .OnDelete(DeleteBehavior.Restrict);

        // SATIŞ - İKİNCİ STOK İLİŞKİSİ (isteğe bağlı — sadece çift taraflı satışta dolu)
        modelBuilder.Entity<Satis>()
            .HasOne(s => s.IkinciStok)
            .WithMany(st => st.IkinciSatislar)
            .HasForeignKey(s => s.IkinciStokId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // TAMİR BAKIM - HASTA İLİŞKİSİ (isteğe bağlı — dışarıdan gelen hasta kayıtlı olmayabilir)
        modelBuilder.Entity<TamirBakim>()
            .HasOne(t => t.Hasta)
            .WithMany(h => h.TamirBakimlar)
            .HasForeignKey(t => t.HastaId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // TAMİR BAKIM - STOK İLİŞKİSİ (isteğe bağlı — cihaz bizden alınmamış olabilir)
        modelBuilder.Entity<TamirBakim>()
            .HasOne(t => t.Stok)
            .WithMany(s => s.TamirBakimlar)
            .HasForeignKey(t => t.StokId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // RANDEVU - HASTA İLİŞKİSİ (zorunlu)
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Hasta)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.HastaId)
            .OnDelete(DeleteBehavior.Restrict);

        // ══════════════════════════════════════════════════════
        //  GLOBAL QUERY FILTER — soft delete
        // ══════════════════════════════════════════════════════
        modelBuilder.Entity<Hasta>().HasQueryFilter(h => h.AktifMi);
        modelBuilder.Entity<Stok>().HasQueryFilter(st => st.AktifMi);
        modelBuilder.Entity<Satis>().HasQueryFilter(sa => sa.AktifMi);
        modelBuilder.Entity<TamirBakim>().HasQueryFilter(t => t.AktifMi);
        modelBuilder.Entity<Randevu>().HasQueryFilter(r => r.AktifMi);
        modelBuilder.Entity<Kullanici>().HasQueryFilter(k => k.AktifMi);

        // ══════════════════════════════════════════════════════
        //  BAŞLANGIÇ VERİSİ (SEED DATA)
        // ══════════════════════════════════════════════════════
        var sabitTarih = new DateTime(2026, 1, 1, 9, 0, 0);

        modelBuilder.Entity<Hasta>().HasData(
            new Hasta
            {
                HastaId = 1,
                HastaAd = "Ahmet",
                HastaSoyad = "Yılmaz",
                HastaDogumTarihi = new DateTime(1980, 5, 10),
                HastaCinsiyet = Cinsiyet.Erkek,
                HastaIslem = HastaIslem.CihazDeneme,
                Durum = Durum.Beklemede,
                HastaAdres = "İstanbul, Türkiye",
                HastaTelefon = "05321234567",
                HastaEposta = "ahmet.yilmaz@ornek.com",
                HastaTc = "12345678901",
                VerilenCihaz = "Phonak Audéo Lumity",
                SatisFiyati = 800,
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Hasta
            {
                HastaId = 2,
                HastaAd = "Mehmet",
                HastaSoyad = "Kaya",
                HastaDogumTarihi = new DateTime(1975, 3, 22),
                HastaCinsiyet = Cinsiyet.Erkek,
                HastaIslem = HastaIslem.CihazDeneme,
                Durum = Durum.Beklemede,
                HastaAdres = "Ankara, Türkiye",
                HastaTelefon = "05321234568",
                HastaEposta = null,          // e-postası olmayan hasta örneği
                HastaTc = "12345678902",
                VerilenCihaz = "Oticon More",
                SatisFiyati = 900,
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Hasta
            {
                HastaId = 3,
                HastaAd = "Ayşe",
                HastaSoyad = "Demir",
                HastaDogumTarihi = new DateTime(1990, 8, 20),
                HastaCinsiyet = Cinsiyet.Kadin,
                HastaIslem = HastaIslem.CihazDeneme,
                Durum = Durum.Beklemede,
                HastaAdres = "İzmir, Türkiye",
                HastaTelefon = "05321234569",
                HastaEposta = "ayse.demir@ornek.com",
                HastaTc = "12345678903",
                VerilenCihaz = "Signia Pure Charge&Go",
                SatisFiyati = 1100,
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );

        modelBuilder.Entity<Stok>().HasData(
            new Stok
            {
                StokId = 1,
                MarkaAd = "Phonak",
                ModelAd = "Audéo Lumity",
                SeriNumarasi = "SN1234567890",
                TedarikciAdi = "Phonak Türkiye",
                CihazAdet = 1,
                Durum = StokDurum.Satildi,
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Stok
            {
                StokId = 2,
                MarkaAd = "Oticon",
                ModelAd = "More",
                SeriNumarasi = "SN0987654321",
                TedarikciAdi = "Oticon Türkiye",
                CihazAdet = 1,
                Durum = StokDurum.Satildi,
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Stok
            {
                StokId = 3,
                MarkaAd = "Signia",
                ModelAd = "Pure Charge&Go",
                SeriNumarasi = "SN1122334455",
                TedarikciAdi = "Signia Türkiye",
                CihazAdet = 1,
                Durum = StokDurum.Satildi,
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );

        modelBuilder.Entity<Satis>().HasData(
            new Satis
            {
                SatisId = 1,
                HastaId = 1,
                StokId = 1,
                SatisTarihi = new DateTime(2026, 2, 1),
                CihazYon = CihazYon.Sag,
                SigortaKurumAdi = "Örnek Sigorta A.Ş.",
                OdemeYontemi = OdemeYontemi.Nakit,
                SatisAdet = 1,
                ListeFiyati = 1000,
                SGKOdemesi = 200,
                SatisFiyati = 800,
                IndirimTL = 40,
                IndirimYuzde = 5,
                TeslimTarihi = new DateTime(2026, 2, 15),
                Icmal = "İlk satış",
                ToplamTutar = 760,
                NakitTutar = 760,
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Satis
            {
                SatisId = 2,
                HastaId = 2,
                StokId = 2,
                SatisTarihi = new DateTime(2026, 3, 1),
                CihazYon = CihazYon.Sag,
                SigortaKurumAdi = "Örnek Sigorta A.Ş.",
                OdemeYontemi = OdemeYontemi.KrediKarti,
                SatisAdet = 1,
                ListeFiyati = 1200,
                SGKOdemesi = 300,
                SatisFiyati = 900,
                IndirimTL = 90,
                IndirimYuzde = 10,
                TeslimTarihi = new DateTime(2026, 3, 10),
                Icmal = "İkinci satış",
                ToplamTutar = 810,
                KrediKartiTutar = 810,
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Satis
            {
                SatisId = 3,
                HastaId = 3,
                StokId = 3,
                SatisTarihi = new DateTime(2026, 4, 1),
                CihazYon = CihazYon.Sag,
                SigortaKurumAdi = "Örnek Sigorta A.Ş.",
                OdemeYontemi = OdemeYontemi.KrediKarti,
                SatisAdet = 1,
                ListeFiyati = 1500,
                SGKOdemesi = 400,
                SatisFiyati = 1100,
                IndirimTL = 110,
                IndirimYuzde = 10,
                TeslimTarihi = new DateTime(2026, 4, 5),
                Icmal = "Üçüncü satış",
                ToplamTutar = 990,
                KrediKartiTutar = 990,
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );

        modelBuilder.Entity<TamirBakim>().HasData(
            new TamirBakim
            {
                TamirBakimId = 1,
                HastaId = 1,
                StokId = 1,
                MarkaAd = "Phonak",
                ModelAd = "Audéo Lumity",
                SeriNumarasi = "SN1234567890",
                ServisFirmasi = "Phonak Servis",
                Durum = Durum.Beklemede,
                TamirBakimIslemi = "Hoparlör değişimi",
                TamirBakimFiyati = 500,
                YapilanIslem = "Hoparlör değişimi yapıldı",
                ArizaAciklamasi = "Sağ cihazdan ses gelmiyor",
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new TamirBakim
            {
                TamirBakimId = 2,
                HastaId = 2,
                StokId = 2,
                MarkaAd = "Oticon",
                ModelAd = "More",
                SeriNumarasi = "SN0987654321",
                ServisFirmasi = "Oticon Servis",
                Durum = Durum.Beklemede,
                TamirBakimIslemi = "Düzenli bakım",
                TamirBakimFiyati = 300,
                YapilanIslem = "Düzenli bakım yapıldı",
                ArizaAciklamasi = "Düzenli bakım",
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new TamirBakim
            {
                TamirBakimId = 3,
                HastaId = 3,
                StokId = 3,
                MarkaAd = "Signia",
                ModelAd = "Pure Charge&Go",
                SeriNumarasi = "SN1122334455",
                ServisFirmasi = "Signia Servis",
                Durum = Durum.Beklemede,
                TamirBakimIslemi = "Batarya değişimi",
                TamirBakimFiyati = 200,
                YapilanIslem = "Batarya değişimi yapıldı",
                ArizaAciklamasi = "Batarya ömrü bitmiş",
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );

        modelBuilder.Entity<Randevu>().HasData(
            new Randevu
            {
                RandevuId = 1,
                HastaId = 1,
                RandevuIslem = RandevuIslem.CihazDeneme,
                Durum = Durum.Tamamlandi,
                RandevuTarihi = new DateTime(2026, 1, 20),
                RandevuSaati = new TimeSpan(14, 0, 0),
                Aciklama = "İlk randevu",
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Randevu
            {
                RandevuId = 2,
                HastaId = 2,
                RandevuIslem = RandevuIslem.BirinciAyKontrol,
                Durum = Durum.Beklemede,
                RandevuTarihi = new DateTime(2026, 12, 1),
                RandevuSaati = new TimeSpan(15, 0, 0),
                Aciklama = "Birinci ay kontrolü",
                CreatedDate = sabitTarih,
                AktifMi = true
            },
            new Randevu
            {
                RandevuId = 3,
                HastaId = 3,
                RandevuIslem = RandevuIslem.Ayar,
                Durum = Durum.Beklemede,
                RandevuTarihi = new DateTime(2026, 12, 3),
                RandevuSaati = new TimeSpan(16, 0, 0),
                Aciklama = "Cihaz ayarı",
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );

        // ══════════════════════════════════════════════════════
        //  ADMIN HESABI (kullanıcı adı: admin)
        //  ⚠️ Başlangıç şifresi kaynak kodda yazılmaz; ilk girişten sonra
        //     "Şifre değiştir" sayfasından mutlaka değiştirin.
        // ══════════════════════════════════════════════════════
        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici
            {
                KullaniciId = 1,
                KullaniciAdi = "admin",
                SifreHash = "AQAAAAIAAYagAAAAEO5lkmvtJlk7lV/PfOnCTNDJ0PzEBqPoKhQt+A8Y9ySMZDslMT/ZzRDR6mtcEO8isA==",
                AdSoyad = "Sistem Yöneticisi",
                CreatedDate = sabitTarih,
                AktifMi = true
            }
        );
    }
}
