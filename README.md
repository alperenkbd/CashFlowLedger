Cashflow Ledger

Proje Tanımı
Cashflow Ledger uygulaması bir nakit akışı defter takip uygulamasıdır. Hassas bankacılık işlemlerinin gerektirdiği standartlarla geliştirilmiştir.
Uygulama kapsamında hesap oluşturulmasıyla birlikte kayıt yapan kişiye ait otomatik bir hesap oluşturulmaktadır.
Hesap kapsamında bakiye takip işlemi yapılabilmektedir.
Bankacılık hassas uygulamalarının gerektirdiği ACID prensipleri ve idempotency gibi aynı anda gönderim takibini bir uid ile yaparak
işlemlerin tekrarlı şekilde yapılması engellenecek şekilde kurgulanmıştır. 

Proje Mimarisi
Projede kullanılan teknolojiler:
Frontend - React, Nextjs, styledcomponents
Backend - .NET Core
ORM - EF Core
Database - Postgresql
Containerization - Docker

Bu proje kapsamlı, uçtan uca bir mobil bankacılık uygulaması olarak kurgulanmadı. Amaç, proje tanımındaki kapsamın içinde kalarak uygulamanın temel ve en kritik özelliklerini MVP düzeyinde çıkarmaktı. Bu nedenle para gönderme, hesap görüntüleme ve işlem geçmişi çekirdek akış olarak ele alındı. Bunun dışındaki bankacılık işlemleri bilerek kapsam dışında bırakıldı.

Genel yapı monolith olarak kuruldu. Bu tercih, bir uygulamanın ihtiyaç doğmadan mikroservislere bölünmemesi gerektiği yaklaşımından geliyor. Amazon'un teknik dokümantasyonunda da aynı ilke açıkça anlatılıyor: sistem, gerçekten ayrı servislere ihtiyaç duyduğunda bölünmelidir. Monolith ile mikroservis birbirinin karşısına konmuş iki seçenek gibi görülse de, tek bir uygulama içinde katmanlı ve temiz bir mimari kurmak mümkün. Bu projede de N-Tier ile Clean Architecture birlikte kullanıldı. Katmanların sorumluluğu ayrıldığı için her değişiklik kendi sınırında kalıyor, bağımlılıklar tersine çevrilebiliyor ve SOLID prensiplerini uygulamak daha az maliyetli hale geliyor. İleride havale dışında kart, fatura veya kredi gibi ayrı modüller de aynı ürünün içine girecek olsaydı, Modular Monolith ile Clean Architecture birlikte daha uygun olurdu. Mevcut kapsam tek bir transfer akışına dayandığı için buna gerek görülmedi.

Uygulama dört projeye ayrıldı. Dışarıyla konuşan katman API. İş kuralları Business içinde. Veritabanı erişimi DataAccess içinde. Tabloların karşılığı olan sınıflar Entities içinde. İstek önce API'ye geliyor, gerekirse middleware'lerden geçiyor, sonra iş katmanına iniyor. İş katmanı veri erişimini ve entity'leri kullanıyor. Veri erişim katmanı da entity'lere dayanıyor. En altta PostgreSQL var. Katmanlar birbirine doğrudan new ile bağlanmıyor. Bağımlılıklar uygulamanın açılışında dependency injection ile veriliyor. Servisler ve repository'ler arayüzleri üzerinden çözülüyor. Böylece üst katman, alt katmanın somut sınıfına değil sözleşmesine bağlı kalıyor.

Kullanıcı kaydı sırasında hem kullanıcı hem de hesabı aynı işin parçası. Bu iki yazma Unit of Work ile tek bir işlemde toplanıyor. Biri oluşup diğeri yarım kalırsa kayıt geri alınıyor. Para transferinde de aynı ilke geçerli. Bakiye düşümü, bakiye artışı, işlem kaydı, defter satırları ve idempotency kaydı tek bir veritabanı işleminde tamamlanıyor. İşlem yarıda kesilirse hiçbir satır kalıcı olmuyor. Böylece ACID içindeki atomicity transferin kendisine uygulanmış oluyor. Şema Code First ile yönetiliyor. Entity modelleri ve bağlamdaki kurallar EF Core migration'ına çevriliyor. Uygulama açılırken bekleyen migration varsa veritabanına uygulanıyor.

API tarafında RESTful bir düzen kullanıldı. Kayıt ve giriş api/auth altında. Giriş yapmış kullanıcının hesabı api/accounts/me ile okunuyor. Para gönderme api/transfers üzerinden yapılıyor. İşlem listesi api/transactions adresinden geliyor. Sağlık kontrolü health ucunda ve oturum istemiyor. İstek ve cevaplar entity olarak taşınmıyor. Kayıt, giriş, hesap, transfer ve işlem için ayrı DTO'lar var. İstemciye parola özeti ya da tabloların iç kimlikleri açılmıyor. Hesap cevabında hesap numarası, bakiye, para birimi, durum ve hesap sahibinin adı dönüyor. Transfer cevabı oluşan işlemi, tutarı ve işlem sonrası bakiyeyi taşıyor.

Doğrulama iki adımda duruyor. DTO üzerindeki zorunluluk, uzunluk, e-posta ve tutar aralığı kuralları, istek iş katmanına girmeden 400 ile dönüyor. Mesajlar Türkçe. Transferin kendi kuralları serviste kontrol ediliyor. Idempotency anahtarı zorunlu, gönderen ile alıcı aynı hesap olamıyor, tutar sıfırdan büyük ve en fazla iki kuruş haneli olmalı. İş kuralı bozulursa servis, uygun HTTP koduyla bir iş hatası fırlatıyor. Ortadaki hata katmanı bunu yakalıyor ve cevaba mesajı ile isteğin correlation kimliğini yazıyor. Beklenmeyen hatalar 500 oluyor. Dışarıya yalnızca genel bir mesaj çıkıyor, ayrıntı logda kalıyor. Yeni transfer 201 ile dönüyor. Doğrulama hatası 400, oturumun olmaması ya da token'ın geçersiz olması 401, hesabın bulunamaması 404, aynı anahtarın başka bir istekle tekrar kullanılması 409, yetersiz bakiye ya da pasif hesap 422 olarak ayrıldı.

Kimlik doğrulama JWT ile kuruldu. Kayıt ve giriş, parola kontrolünden sonra bir access token üretiyor. Token kullanıcının kimliğini ve e-posta adresini taşıyor. Hesap, transfer ve işlem uçları bu token olmadan açılmıyor. İstemci token'ı Authorization: Bearer başlığında gönderiyor. Süresi dolan ya da bozuk token 401 döndürüyor ve tarayıcıdaki oturum siliniyor. Parola düz metin olarak tutulmuyor. Kayıtta BCrypt ile özetleniyor, girişte aynı özetle karşılaştırılıyor. Cevaplarda ve loglarda parola ya da token yok. Transfer loguna işlem numarası, hesap numaraları, tutar ve red sebebi yazılıyor. Gizli ayarlar koda gömülü değil. Yerel geliştirmede bağlantı cümlesi geliştirme ayar dosyasında. Docker ortamında bağlantı cümlesi ve JWT anahtarı .env dosyasından geliyor. Bu dosyalar depoya girmiyor. Tarayıcıdan gelen istekler için CORS yalnızca frontend adresine açık. Veritabanında bakiye, tutar ve iki hesabın farklı olması için kontrol kısıtları da bulunuyor.

Uygulama iki şekilde ayağa kalkıyor. Geliştirmede API yerelde, veritabanı makinedeki PostgreSQL ve frontend geliştirme sunucusunda çalışıyor. Dağıtım tarafı Docker ile üç servise ayrıldı: veritabanı, API ve frontend. API, veritabanı sağlıklı olana kadar bekliyor. Açıldığında bekleyen migration varsa onu uyguluyor. Frontend imajı derlenirken API adresini alıyor. Konteynerin içinde ortam Production olarak ayarlanıyor. Bağlantı bilgisi, JWT anahtarı ve izin verilen origin ortam değişkenleriyle veriliyor. API'nin sağlık ucu veritabanına gerçekten bağlanabildiğini kontrol ediyor. Her isteğe bir correlation kimliği yazılıyor. Uygulama kapanırken sürmekte olan isteğin bitmesi için kısa bir süre bekleniyor. Dockerfile girişleri, kapanış sinyalinin uygulamanın kendisine ulaşacağı biçimde yazıldı.


Proje Kurulumu

Kurulum adımlarını depoyu ilk kez açan biri uygulayabilsin diye, commit edilen ayar dosyalarındaki port ve ortam değişkeni adlarına bakıyorum. Şifrelerin değerini yazmayacağım.

Depoyu ilk kez alan biri uygulamayı iki yoldan ayağa kaldırabilir. Docker yolu makineye .NET, Node veya PostgreSQL kurmayı gerektirmez. Yerel yol ise API ve arayüzü ayrı ayrı çalıştırıp geliştirme yapmaya uygundur. Parola ve JWT anahtarı depoda yoktur. Bunları aşağıdaki dosyalara kendin yazarsın. Bu dosyalar gitignore içinde olduğu için sonradan commit edilmez.

Docker ile çalıştırma
Bilgisayarda Docker Desktop kurulu ve çalışır durumda olmalı. 3000, 5227 ve 5433 portları boş olmalı.

Depoyu indirip kök klasöre geç.


git clone https://github.com/alperenkbd/CashFlowLedger.git
cd CashFlowLedger
Kökte, docker-compose.yml ile aynı yerde, .env adında bir dosya oluştur. Üç satır yaz. Şifreyi kendin belirle ve iki yerde aynı değeri kullan. JWT anahtarı en az 32 karakter olsun.


POSTGRES_PASSWORD=buraya-bir-sifre
ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=CashFlowLedger;Username=postgres;Password=buraya-bir-sifre
Jwt__Key=en-az-otuz-iki-karakterlik-gizli-anahtar
Host=db ifadesi bilerek böyle. API konteyneri veritabanına Docker ağı üzerinden db adıyla bağlanır.

Kök klasörde yığını başlat.


docker compose up --build
İlk seferde imajlar iner ve derlenir. Veritabanı hazır olduktan sonra API açılır ve tabloları migration ile kendisi oluşturur. Bittiğinde üç adres hazırdır. Arayüz http://localhost:3000, API http://localhost:5227, sağlık kontrolü http://localhost:5227/health adresindedir. Sağlık ucu Healthy diyorsa veritabanı bağlantısı tamamdır. Arayüzden kayıt olup hesabı görebilirsin.

Kapatmak için aynı klasörde docker compose down yeterlidir. Veriler volume içinde kalır. Veritabanını da silmek istersen docker compose down -v kullanılır.

İstersen veritabanına pgAdmin ile de bakabilirsin. Bağlanılacak yer makinedeki yerel PostgreSQL değil, Docker'daki sunucudur. Host localhost, port 5433, veritabanı CashFlowLedger, kullanıcı postgres, parola .env içine yazdığın değerdir.

Yerel geliştirme
Bu yolda makinede .NET 8 SDK, Node.js 20 veya üzeri ve çalışan bir PostgreSQL gerekir.

Depoyu aynı şekilde klonla. PostgreSQL'de CashFlowLedger adında boş bir veritabanı aç. Kullanıcının bu veritabanını oluşturma ve tablo yaratma yetkisi olmalı.

API'nin geliştirme ayarını oluştur. Dosyanın yolu CashFlowLedger-Backend/CashFlowLedger/CashFlowLedger.API/appsettings.Development.json olmalı. İçine kendi bağlantı bilgini yaz.


{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=CashFlowLedger;Username=postgres;Password=senin-sifren"
  }
}
Bu dosya da gitignore içindedir. JWT anahtarı geliştirme için depodaki appsettings.json dosyasından okunur.

API'yi http profiliyle başlat. Komutu çözüm klasöründe çalıştır.


cd CashFlowLedger-Backend/CashFlowLedger
dotnet run --project CashFlowLedger.API --launch-profile http
API http://localhost:5227 adresinde açılır. Açılışta tablolar yoksa migration ile oluşur. Swagger aynı adresin /swagger yolundadır.

Ayrı bir terminalde arayüzü kur ve başlat.


cd CashFlowLedger-Frontend
npm install
npm run dev
Arayüz http://localhost:3000 adresine gelir ve API'ye varsayılan olarak http://localhost:5227 üzerinden gider. Ek bir ayar dosyası gerekmez. Tarayıcıdan kayıt olup giriş yapabilirsin.


Proje Gösterim ve Detaylar
