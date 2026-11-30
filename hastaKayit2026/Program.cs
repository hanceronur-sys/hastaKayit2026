using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using hastaKayit2026.Data;

var builder = WebApplication.CreateBuilder(args);

// "SameAsRequest": istek HTTPS ise çerez "Secure" işaretlenir.
// Canlıda UseHttpsRedirection + HSTS tüm trafiği HTTPS'e yönlendirdiği için çerezler yine sadece HTTPS ile gider.
// ("Always" kullanılırsa, hosting isteği uygulamaya HTTP olarak ilettiğinde antiforgery
//  "current request is not an SSL request" hatası verip giriş sayfası 500 döner.)
var cerezGuvenligi = CookieSecurePolicy.SameAsRequest;

// Hosting önünde ters vekil (proxy / load balancer) varsa gerçek şemayı (https) ve istemci IP'sini al
builder.Services.Configure<ForwardedHeadersOptions>(secenekler =>
{
    secenekler.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    secenekler.KnownIPNetworks.Clear();
    secenekler.KnownProxies.Clear();
});

// ── 1. MVC + "giriş zorunlu" filtresi ───────────────────────
//
// ⭐ Neden global filtre, her controller'a [Authorize] değil?
//    Yarın yeni bir controller yazıp [Authorize] koymayı unutursan
//    o sayfa herkese açık kalır. Global filtreyle varsayılan KAPALI olur.
//    GÜVENLİK İLKESİ: varsayılan hep en kısıtlayıcı seçenek olmalı.
builder.Services.AddControllersWithViews(secenekler =>
{
    var politika = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    secenekler.Filters.Add(new AuthorizeFilter(politika));

    // Tüm POST isteklerinde CSRF jetonu zorunlu (bir action'da [ValidateAntiForgeryToken] unutulsa bile)
    secenekler.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Para alanları: "1250.50" ve "1250,50" ikisi de doğru okunsun (bkz. OndalikModelBinder)
    secenekler.ModelBinderProviders.Insert(0, new OndalikModelBinderProvider());
});

// ── 2. Çerez tabanlı kimlik doğrulama ───────────────────────
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(secenekler =>
    {
        secenekler.LoginPath = "/Hesap/Giris";
        secenekler.ReturnUrlParameter = "donusUrl";   // controller parametresiyle aynı olmalı!
        secenekler.ExpireTimeSpan = TimeSpan.FromHours(8);
        secenekler.SlidingExpiration = true;
        secenekler.Cookie.HttpOnly = true;             // JS erişemez → XSS koruması
        secenekler.Cookie.SameSite = SameSiteMode.Lax; // CSRF koruması
        secenekler.Cookie.SecurePolicy = cerezGuvenligi;
        secenekler.Cookie.Name = "HastaKayit.Oturum";
    });

builder.Services.AddAntiforgery(secenekler =>
{
    secenekler.Cookie.SecurePolicy = cerezGuvenligi;
    secenekler.Cookie.HttpOnly = true;
});

builder.Services.Configure<CookieTempDataProviderOptions>(secenekler =>
    secenekler.Cookie.SecurePolicy = cerezGuvenligi);

// ── 3. İstek boyutu sınırları ───────────────────────────────
//    Uygulamada dosya yükleme yok; dev boyutlu istekler sunucuyu yormasın.
const long azamiIstekBoyutu = 1 * 1024 * 1024;   // 1 MB

builder.WebHost.ConfigureKestrel(secenekler => secenekler.Limits.MaxRequestBodySize = azamiIstekBoyutu);
builder.Services.Configure<IISServerOptions>(secenekler => secenekler.MaxRequestBodySize = azamiIstekBoyutu);
builder.Services.Configure<FormOptions>(secenekler =>
{
    secenekler.ValueLengthLimit = 64 * 1024;      // tek bir form alanı en fazla 64 KB
    secenekler.ValueCountLimit = 200;
    secenekler.KeyLengthLimit = 256;
    secenekler.MultipartBodyLengthLimit = azamiIstekBoyutu;
});

// ── 4. Hız sınırlama (rate limiting) ────────────────────────
//    • Genel: aynı IP'den dakikada en fazla 300 istek → sayfa bombardımanı engellenir.
//    • Giriş: aynı IP'den dakikada en fazla 5 deneme → şifre tahmin (brute force) engellenir.
builder.Services.AddRateLimiter(secenekler =>
{
    static string IpAdresi(HttpContext baglam) =>
        baglam.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor";

    secenekler.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(baglam =>
        RateLimitPartition.GetFixedWindowLimiter(IpAdresi(baglam), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 300,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    secenekler.AddPolicy(HizSiniri.Giris, baglam =>
        RateLimitPartition.GetFixedWindowLimiter(IpAdresi(baglam), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    secenekler.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    secenekler.OnRejected = async (baglam, iptal) =>
    {
        baglam.HttpContext.Response.Headers.RetryAfter = "60";
        baglam.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await baglam.HttpContext.Response.WriteAsync(
            "Çok fazla istek gönderildi. Lütfen bir dakika sonra tekrar deneyin.", iptal);
    };
});

// ── 5. Veritabanı ───────────────────────────────────────────
//    Bağlantı dizesi (şifre içerir) kaynak kodda DEĞİL:
//      • Geliştirme : dotnet user-secrets
//      • Canlı      : appsettings.Production.json (Git'e girmez) veya
//                     ConnectionStrings__HastaKayitDb ortam değişkeni
var baglantiDizesi = builder.Configuration.GetConnectionString("HastaKayitDb");
if (string.IsNullOrWhiteSpace(baglantiDizesi))
    throw new InvalidOperationException(
        "'HastaKayitDb' bağlantı dizesi bulunamadı. user-secrets, appsettings.Production.json " +
        "veya ConnectionStrings__HastaKayitDb ortam değişkeni ile tanımlayın.");

builder.Services.AddDbContext<HastaKayitDbContext>(secenekler =>
{
    secenekler.UseSqlServer(baglantiDizesi);

    // ⭐ Sadece GELİŞTİRME ortamında: üretilen SQL'i konsola yaz
    if (builder.Environment.IsDevelopment())
    {
        secenekler.LogTo(Console.WriteLine, LogLevel.Information);

        // Parametre DEĞERLERİNİ de göster
        // ⚠️ Canlıda ASLA açma — şifreler, TC numaraları loglara düşer!
        secenekler.EnableSensitiveDataLogging();
    }
});

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ── Güvenlik başlıkları ─────────────────────────────────────
//    CSP: sadece kendi sunucumuzdaki betikler çalışır → enjekte edilen <script> çalışmaz (XSS).
//    frame-ancestors / X-Frame-Options: site başka sitede iframe içine alınamaz (clickjacking).
var icerikPolitikasi =
    "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; " +
    "img-src 'self' data:; font-src 'self'; object-src 'none'; base-uri 'self'; " +
    "form-action 'self'; frame-ancestors 'none'; connect-src 'self'" +
    // Geliştirmede Visual Studio'nun otomatik yenileme (hot reload) bağlantısına izin ver
    (app.Environment.IsDevelopment() ? " ws: wss: http://localhost:* https://localhost:*" : "");

app.Use(async (baglam, sonraki) =>
{
    var basliklar = baglam.Response.Headers;
    basliklar.ContentSecurityPolicy = icerikPolitikasi;
    basliklar.XContentTypeOptions = "nosniff";
    basliklar.XFrameOptions = "DENY";
    basliklar["Referrer-Policy"] = "same-origin";
    basliklar["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await sonraki();
});

// ── Kültür: tarih/para biçimleri sunucunun diline göre değişmesin, hep Türkçe olsun ──
var trKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trKultur),
    SupportedCultures = new[] { trKultur },
    SupportedUICultures = new[] { trKultur }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();

// ⭐⭐ SIRA KRİTİK
app.UseAuthentication();   // ÖNCE: "sen kimsin?" (çerezi okur)
app.UseAuthorization();    // SONRA: "girebilir mi?" (filtreyi uygular)

// Hasta bilgisi içeren sayfalar tarayıcı önbelleğine yazılmasın
// (çıkış yaptıktan sonra "geri" tuşuyla görülemesin)
app.Use(async (baglam, sonraki) =>
{
    baglam.Response.Headers.CacheControl = "no-store, no-cache";
    baglam.Response.Headers.Pragma = "no-cache";
    await sonraki();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
