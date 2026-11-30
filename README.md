# hastaKayit2026


**Bitirme Projesi (Hasta Kayıt Sistemi)

Proje Adı : Hasta Kayıt Sistemi

Proje Türü : Web Uygulaması

Ön Yüz (Frontend) : Bootstrap, CSS, HTML, Javascript

Arka Yüz (Backend) : [ASP.NET](http://asp.net) Core MVC ve Entity Framework

Veritabanı : MSSQL, Entity Framework

Sürüm Kontrolü : Git - GitHub

Amaç;

İşitme cihazları sektöründeki açığı kapatmak amacıyla yola çıktım. Bu sistemle Hasta kaydı, satışların kaydı, cihazların stok takibi, randevuların sistemli takibi, tamire gelen cihazların takibi gibi konularda sistemleşmek ve raporlama imkanını kolaylaştırmayı hedefledim.

Eklenecekler;

Sistem şu anda sadece işitme cihazı stoğunu tutuyor. Sonrasında diğer ürünler içinde (Pil, Yedek Parça, Boynuz, Temizleme Tableti, Kurutma Tableti gibi) aynı şekilde stok takip sistemi kurulacak. Ve bunun yanında şu anda sadece satışların ciro hesabı tutuluyor. Kasa hesabı da daha sonra eklenecek. Bu kısımlar biraz karmaşık olduğu için sonraya bıraktım.


| **Yapılacak İşlem** | **Bakılacak Yer**                                                    |
| ---------------------- | --------------------------------------------------------------------- |
| Panel                  | GorevTakipEF                                                          |
| Hasta Yönetimi        | UBYS\_EF - Öğrenci Bölümü                                        |
| Stok Yönetimi         | GorevTakipEF - Görev Bölümü                                       |
| Satış Yönetimi      | UBYS\_EF - Öğrenciler,GorevTakipEF - Görevler,IKYonetim - İzinler |
| Tamir-Bakım           | GorevTakipEF - Görev Bölümü                                       |
| Randevu Yönetimi      | GorevTakipEF - Görev Bölümü                                       |
| İşlemler Alanı      | Enum ile belirtilecek                                                 |
| Durum Alanı           | Enum ile belirtilecek                                                 |
| Ödeme Yöntemi        | Enum ile belirtilecek                                                 |

Hasta Kayıt Sistemi - 2026

1. Adım : Database Oluşturma

[MonsterASP.NET](http://monsterasp.net) ‘ te database oluşturuyoruz. Bu oluşturduğumuz database bilgileriyle SQL Server Management Studio ya giriş yapıp tabloların oluştuğunu kontrol ediyoruz. Bu database bilgilerini dosyalarımız oluşunca appsettings.json ve appsettings.Development.json kısmına kaydediyoruz.

2. Adım : GitHub Repo Oluşturma

GitHub hesabımıza girip repo kısmından yeni repo oluşturuyoruz. Repomuzun ismini (hastaKayit2026) ve diğer bilgileri girip repoyu oluşturuyoruz.

3. Adım : V.S.Code da Proje Dosyalarını Oluşturma

Repo oluştuktan sonra Visual Studio Code da ( Clone Git Repository ) kısmına tıklıyoruz ve yukarıdan Clone from GitHub a tıklıyoruz ve oluşturduğumuz repoyu seçip bilgisayarda belgelerin içine kaydediyoruz.  Ve açılan bildirime open diyoruz sonra ropo dosyamız solda görünüyor. Daha sonra terminalde dotnet new mvc -n hastaKayit2026 diyerek proje dosyalarını oluşturuyoruz. V.S.Code da sol kısımda proje dosyalarının görünmesi lazım. Dosyalar göründükten sonra terminalde cd hastaKayit2026 deyip projenin içine giriyoruz.

Not : Bu kısımlar 08.09.206 ve 22.09.2026 tarihlerinde ders videolarında var.

4. Adım : Ef Core Paketlerinin Kurulumu

1) SQL Server sağlayıcısı — EF'in SQL Server ile konuşmasını sağlar

dotnet add package Microsoft.EntityFrameworkCore.SqlServer

2) Tasarım zamanı desteği — migration üretmek için gerekli

dotnet add package Microsoft.EntityFrameworkCore.Design

3) Komut satırı aracı (global, bir kez kurulur)

dotnet tool install --global dotnet-ef

bu paketlerin kurulumunu yapıyoruz.

5. Adım: Models Dosyalarını Oluşturma

En başta model sınıfının dosyalarını oluşturuyoruz. Bütün projelerde bu şekilde yapıyoruz.

[Enum.cs](http://enum.cs)

Models içerisine [Enum.cs](http://enum.cs) dosyasını oluşturuyoruz. Burada öncelik, durum gibi kısıtlı değerleri burada tutuyoruz. Databasede oluşturmadan Enum içinde bu tarz kısıtlı değerler kullanılır. Hem daha kullanışlı hemde daha güvenli.

[DashboardViewModels.cs](http://dashboardviewmodels.cs)

Models içinde Panel için [DashboardViewModels.cs](http://dashboardviewmodels.cs) dosyasını oluşturuyoruz.

[Hasta.cs](http://hastayonetim.cs)

Models içerisinde [Hasta.cs](http://hastayonetim.cs) dosyasını oluşturuyoruz.

[Stok.cs](http://stokyonetimi.cs)

Models içerisinde [Stok.cs](http://stokyonetimi.cs) dosyasını oluşturuyoruz.

[StokViewModel.cs](http://stokviewmodel.cs)

Models içerisine [StokViewModel.cs](http://stokviewmodel.cs) dosyası Claude ile birlikte oluşturuldu.

[Satis.cs](http://satisyonetimi.cs)

Models içerisinde [Satis.cs](http://satisyonetimi.cs) dosyasını oluşturuyoruz.

[TamirBakim.cs](http://tamirbakim.cs)

Models içerisinde [TamirBakim.cs](http://tamirbakim.cs) dosyasını oluşturuyoruz.

[Randevu.cs](http://randevuyonetimi.cs)

Models içerisinde [Randevu.cs](http://randevuyonetimi.cs) dosyasını oluşturuyoruz.

[Kullanici.cs](http://kullanici.cs)

Models içerisinde [Kullanici.cs](http://kullanici.cs) dosyasını oluşturuyoruz.

6. Adım: Data Klasörü Oluşturmak

Data klasörünü oluşturuyoruz. Data klasörünün içine aşağıdaki dosyaları oluşturuyoruz.

[HastaKayitDbContext.cs](http://hastakayitdbcontext.cs)

Data içerisinde [HastaKayitDbContext.cs](http://hastakayitdbcontext.cs) dosyasını oluşturuyoruz.

[SifreYardimcisi.cs](http://sifreyardimcisi.cs)

Data içerisinde [SifreYardimcisi.cs](http://sifreyardimcisi.cs) dosyasını oluşturuyoruz.

[OndalikModelBinder.cs](http://ondalikmodelbinder.cs), [CsvYardimcisi.cs](http://cvsyardimcisi.cs), [Sayfalama.cs](http://sayfalama.cs) ve [SecimListeleri.cs](http://secimlisteleri.cs) dosyalarını oluşturuyoruz. Bu kısım Claude ile birlikte oluşturuldu.

7. Adım: Layout.cshtml Dosyasını oluşturmak

Sitenin sol kısmındaki yönetim menü alanını ve sağ kısımdaki içerik alanını (Renderbody) gösterdiğimiz bölümü oluşturuyoruz. Daha sonra Views içinde Home klasörünün altında Index.cshtml dosyasını oluşturuyoruz.

8. Adım: Migrations Oluşturmak

Buraya kadar geldikten sonra terminalde;

dotnet ef migrations add IlkOlusturma diyerek ilk migration oluşturuyoruz. Daha sonra  yine terminalde; dotnet ef database update diyerek databaseye kaydediyoruz.

Sonra aynı işlemi Başlangıç verisi içinde yapıyoruz. Yine terminalde;

dotnet ef migrations add BaslangicVerisi diyerek ikinci migration oluşturuyoruz. ve bunuda yine terminalde; dotnet ef database update diyerek databaseye kaydediyoruz.

Sonra aynı işlemi AdminKullanicisi için yapıyoruz. Terminalde;

dotnet ef migrations add AdminKullanicisi diyerek üçüncü migration oluşturuyoruz. Daha sonra  yine terminalde; dotnet ef database update diyerek databaseye kaydediyoruz. Bu sonuncu işlemi login sayfasını yaparken yapıyoruz.

[KarmaOdeme.cs](http://karmaodeme.cs) ve [DisaridanHastaTamir.cs](http://disaridanhastatamir.cs), [CiftCihazIkinciStok.cs](http://ciftcihazikincistok.cs),  migrationları Claude ile birlikte oluşturuldu.

9. Adım: Login Sayfasını Oluşturmak

[Kullanici.cs](http://kullanici.cs)

Models içerisinde [Kullanici.cs](http://kullanici.cs) dosyasını oluşturuyoruz.

[SifreYardimcisi.cs](http://sifreyardimcisi.cs)

Data içerisinde [SifreYardimcisi.cs](http://sifreyardimcisi.cs) dosyasını oluşturuyoruz.

[HesapController.cs](http://hesapcontroller.cs)

Controllers içinde [HesapController.cs](http://hesapcontroller.cs) dosyasını oluşturuyoruz.

Views - Hesap - Giris.cshtml

Views içerisinde Hesap klasörünü ekleyip bunun içine de Giris.cshtml dosyasını oluşturuyoruz.

Bu işlemlerden sonra SHA256 sitesinden şifre hashleme işlemini yapıp  SQL Server Management Studio da  kullanıcı tarafına kaydediyoruz. Ve daha sonra terminalde AdminKullanicisi migrations oluşturuyoruz. 8. Adımda nasıl olacağı anlatıldı.

10. Adım: Controllers Dosyalarını Oluşturmak

İsimler Modelste olduğu gibi birebir aynı olmalıdır. Modelste oluşturduğumuz tüm dosyaların Controllers dosyalarını da oluşturuyoruz. Burası işlemlerin asıl yapıldığı yer. Kodların harekete geçme emrini aldığı bölüm burasıdır.

[HastaController.cs](http://hastacontroller.cs)

Controllers içerisinde [HastaController.cs](http://hastacontroller.cs) dosyasını oluşturuyoruz.

[HesapController.cs](http://hesapcontroller.cs)

Controllers içerisinde [HesapController.cs](http://hesapcontroller.cs) dosyasını oluşturuyoruz.

[RandevuController.cs](http://randevucontroller.cs)

Controllers içerisinde [RandevuController.cs](http://randevucontroller.cs) dosyasını oluşturuyoruz.

[SatisController.cs](http://satiscontroller.cs)

Controllers içerisinde [SatisController.cs](http://satiscontroller.cs) dosyasını oluşturuyoruz. Bu bölümde fiyat ve hesaplamalar yapıldığı için Claude

[StokController.cs](http://stokcontroller.cs)

Controllers içerisinde [StokController.cs](http://satiscontroller.cs) dosyasını oluşturuyoruz.

[TamirBakimController.cs](http://tamirbakimcontroller.cs)

Controllers içerisinde [TamirBakimController.cs](http://tamirbakimcontroller.cs) dosyasını oluşturuyoruz.

[HesapController.cs](http://hesapcontroller.cs)

Login sayfası için [HesapController.cs](http://hesapcontroller.cs) dosyasını oluşturuyoruz.

Şifre Değiştir bölümü için Controllers içerisinde [SifreController.cs](http://sifrecontroller.cs) dosyasını oluşturuyoruz.

11. Adım: Views Klasörlerini ve Dosyalarını Oluşturmak

Views içerisini sırasıyla Hasta, Randevu, Satis, Sifre, Stok ve Tamir Bakim klasörlerini ekliyoruz. Burada dikkat etmemiz gereken nokta isimlerin Controllers da ve Modeldekilerle birebir aynı olması gerekmektedir.

Daha sonra bu her birinin içerisine Index.cshtml, Create.cshtml, Delete.cshtml, Details.cshtml ve Edit.cshtml dosyalarını oluşturuyoruz.

12. Adım: Yayına Almak

Visual Studio Code terminale dotnet publish -c Release -o ./publish yazıyoruz ve projeyi publish ediyoruz. Daha sonra Database de Website oluşturuyoruz. FileZilla uygulamasında oluşturduğumuz website bilgileriyle giriş yapıyoruz. Giriş yaptıktan sonra projenin bulunduğu klasörü seçip içerisinde terminalden oluşturduğumuz publish dosyasını seçiyoruz. Publish dosyasındaki verileri wwwroot klasörüne taşıyoruz. Aktarım tamamlandıktan sonra projeyi yayına almış oluyoruz.

**
