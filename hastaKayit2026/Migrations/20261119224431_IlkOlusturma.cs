using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace hastaKayit2026.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hastalar",
                columns: table => new
                {
                    HastaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HastaAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HastaSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HastaDogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HastaCinsiyet = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HastaIslem = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HastaAdres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    HastaTelefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HastaEposta = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    HastaTc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    VerilenCihaz = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    BizeNasilUlastiniz = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hastalar", x => x.HastaId);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    KullaniciId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.KullaniciId);
                });

            migrationBuilder.CreateTable(
                name: "Stoklar",
                columns: table => new
                {
                    StokId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarkaAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModelAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SeriNumarasi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CihazAdet = table.Column<int>(type: "int", nullable: false),
                    TedarikciAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stoklar", x => x.StokId);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    RandevuId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HastaId = table.Column<long>(type: "bigint", nullable: false),
                    RandevuIslem = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RandevuTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RandevuSaati = table.Column<TimeSpan>(type: "time", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.RandevuId);
                    table.ForeignKey(
                        name: "FK_Randevular_Hastalar_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Hastalar",
                        principalColumn: "HastaId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Satislar",
                columns: table => new
                {
                    SatisId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HastaId = table.Column<long>(type: "bigint", nullable: false),
                    StokId = table.Column<long>(type: "bigint", nullable: false),
                    SatisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CihazYon = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SigortaKurumAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OdemeYontemi = table.Column<int>(type: "int", nullable: false),
                    SatisAdet = table.Column<int>(type: "int", nullable: false),
                    ListeFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SGKOdemesi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IndirimYuzde = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IndirimTL = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TeslimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Icmal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Satislar", x => x.SatisId);
                    table.ForeignKey(
                        name: "FK_Satislar_Hastalar_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Hastalar",
                        principalColumn: "HastaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Satislar_Stoklar_StokId",
                        column: x => x.StokId,
                        principalTable: "Stoklar",
                        principalColumn: "StokId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TamirBakimlar",
                columns: table => new
                {
                    TamirBakimId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HastaId = table.Column<long>(type: "bigint", nullable: false),
                    StokId = table.Column<long>(type: "bigint", nullable: true),
                    MarkaAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModelAd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SeriNumarasi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ServisFirmasi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TamirBakimIslemi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TamirBakimFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    YapilanIslem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArizaAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TamirBakimlar", x => x.TamirBakimId);
                    table.ForeignKey(
                        name: "FK_TamirBakimlar_Hastalar_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Hastalar",
                        principalColumn: "HastaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TamirBakimlar_Stoklar_StokId",
                        column: x => x.StokId,
                        principalTable: "Stoklar",
                        principalColumn: "StokId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Hastalar",
                columns: new[] { "HastaId", "Aciklama", "AktifMi", "BizeNasilUlastiniz", "CreatedDate", "Durum", "HastaAd", "HastaAdres", "HastaCinsiyet", "HastaDogumTarihi", "HastaEposta", "HastaIslem", "HastaSoyad", "HastaTc", "HastaTelefon", "SatisFiyati", "UpdatedDate", "VerilenCihaz" },
                values: new object[,]
                {
                    { 1L, null, true, null, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", "Ahmet", "İstanbul, Türkiye", "Erkek", new DateTime(1980, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmet.yilmaz@ornek.com", "CihazDeneme", "Yılmaz", "12345678901", "05321234567", 800m, null, "Phonak Audéo Lumity" },
                    { 2L, null, true, null, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", "Mehmet", "Ankara, Türkiye", "Erkek", new DateTime(1975, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "CihazDeneme", "Kaya", "12345678902", "05321234568", 900m, null, "Oticon More" },
                    { 3L, null, true, null, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", "Ayşe", "İzmir, Türkiye", "Kadin", new DateTime(1990, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayse.demir@ornek.com", "CihazDeneme", "Demir", "12345678903", "05321234569", 1100m, null, "Signia Pure Charge&Go" }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "KullaniciId", "AdSoyad", "AktifMi", "CreatedDate", "KullaniciAdi", "SifreHash" },
                values: new object[] { 1L, "Sistem Yöneticisi", true, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "admin", "33ae2b4dac7961ecf4857ada0e67e75c98833465e882106b995050ea652af9a8" });

            migrationBuilder.InsertData(
                table: "Stoklar",
                columns: new[] { "StokId", "AktifMi", "CihazAdet", "CreatedDate", "Durum", "MarkaAd", "ModelAd", "SeriNumarasi", "TedarikciAdi", "UpdatedDate" },
                values: new object[,]
                {
                    { 1L, true, 1, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Satildi", "Phonak", "Audéo Lumity", "SN1234567890", "Phonak Türkiye", null },
                    { 2L, true, 1, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Satildi", "Oticon", "More", "SN0987654321", "Oticon Türkiye", null },
                    { 3L, true, 1, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Satildi", "Signia", "Pure Charge&Go", "SN1122334455", "Signia Türkiye", null }
                });

            migrationBuilder.InsertData(
                table: "Randevular",
                columns: new[] { "RandevuId", "Aciklama", "AktifMi", "CreatedDate", "Durum", "HastaId", "RandevuIslem", "RandevuSaati", "RandevuTarihi", "UpdatedDate" },
                values: new object[,]
                {
                    { 1L, "İlk randevu", true, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Tamamlandi", 1L, "CihazDeneme", new TimeSpan(0, 14, 0, 0, 0), new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 2L, "Birinci ay kontrolü", true, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 2L, "BirinciAyKontrol", new TimeSpan(0, 15, 0, 0, 0), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 3L, "Cihaz ayarı", true, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 3L, "Ayar", new TimeSpan(0, 16, 0, 0, 0), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Satislar",
                columns: new[] { "SatisId", "AktifMi", "CihazYon", "CreatedDate", "HastaId", "Icmal", "IndirimTL", "IndirimYuzde", "ListeFiyati", "OdemeYontemi", "SGKOdemesi", "SatisAdet", "SatisFiyati", "SatisTarihi", "SigortaKurumAdi", "StokId", "TeslimTarihi", "ToplamTutar", "UpdatedDate" },
                values: new object[,]
                {
                    { 1L, true, "Sag", new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 1L, "İlk satış", 40m, 5m, 1000m, 1, 200m, 1, 800m, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Örnek Sigorta A.Ş.", 1L, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 760m, null },
                    { 2L, true, "Sag", new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 2L, "İkinci satış", 90m, 10m, 1200m, 2, 300m, 1, 900m, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Örnek Sigorta A.Ş.", 2L, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 810m, null },
                    { 3L, true, "Sag", new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 3L, "Üçüncü satış", 110m, 10m, 1500m, 2, 400m, 1, 1100m, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Örnek Sigorta A.Ş.", 3L, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 990m, null }
                });

            migrationBuilder.InsertData(
                table: "TamirBakimlar",
                columns: new[] { "TamirBakimId", "AktifMi", "ArizaAciklamasi", "CreatedDate", "Durum", "HastaId", "MarkaAd", "ModelAd", "SeriNumarasi", "ServisFirmasi", "StokId", "TamirBakimFiyati", "TamirBakimIslemi", "UpdatedDate", "YapilanIslem" },
                values: new object[,]
                {
                    { 1L, true, "Sağ cihazdan ses gelmiyor", new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 1L, "Phonak", "Audéo Lumity", "SN1234567890", "Phonak Servis", 1L, 500m, "Hoparlör değişimi", null, "Hoparlör değişimi yapıldı" },
                    { 2L, true, "Düzenli bakım", new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 2L, "Oticon", "More", "SN0987654321", "Oticon Servis", 2L, 300m, "Düzenli bakım", null, "Düzenli bakım yapıldı" },
                    { 3L, true, "Batarya ömrü bitmiş", new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Beklemede", 3L, "Signia", "Pure Charge&Go", "SN1122334455", "Signia Servis", 3L, 200m, "Batarya değişimi", null, "Batarya değişimi yapıldı" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hastalar_HastaEposta",
                table: "Hastalar",
                column: "HastaEposta",
                unique: true,
                filter: "[HastaEposta] IS NOT NULL AND [AktifMi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Hastalar_HastaTc",
                table: "Hastalar",
                column: "HastaTc",
                unique: true,
                filter: "[AktifMi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HastaId",
                table: "Randevular",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_HastaId",
                table: "Satislar",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_StokId",
                table: "Satislar",
                column: "StokId");

            migrationBuilder.CreateIndex(
                name: "IX_Stoklar_SeriNumarasi",
                table: "Stoklar",
                column: "SeriNumarasi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TamirBakimlar_HastaId",
                table: "TamirBakimlar",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_TamirBakimlar_StokId",
                table: "TamirBakimlar",
                column: "StokId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Satislar");

            migrationBuilder.DropTable(
                name: "TamirBakimlar");

            migrationBuilder.DropTable(
                name: "Hastalar");

            migrationBuilder.DropTable(
                name: "Stoklar");
        }
    }
}
