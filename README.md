# ATS AI

ATS AI, işveren ve aday tarafını aynı uygulamada birleştiren, yapay zeka destekli bir işe alım takip sistemidir.

- İşverenler ilan oluşturur, yetenek eşleşmelerini yönetir ve başvuruları AI skoru/geri bildirimi ile görür.
- Adaylar açık ilanları görüntüler, CV yükleyerek başvuru yapar ve başvurularını takip eder.

## Özellikler

- Rol bazlı kimlik doğrulama (`Employer`, `Candidate`)
- İşveren paneli
- İlan yönetimi
- Yetenek yönetimi
- Başvuru listeleme ve AI değerlendirme sonuçları
- Aday paneli
- İlan listeleme
- Bootstrap modal ile CV yükleyerek başvuru
- Başvuru geçmişi görüntüleme
- CV metni çıkarımı (PDF)
- Gemini API ile AI analiz (skor + feedback)

## Teknoloji Yığını

- ASP.NET Core MVC (.NET 9)
- Entity Framework Core + SQL Server
- ASP.NET Core Identity
- Bootstrap 5
- PdfPig
- Gemini API

## Proje Yapısı

- `Controllers/Employer`: İşveren paneli controller'ları
- `Controllers/Candidate`: Aday paneli controller'ları
- `Views/Shared/_EmployerLayout.cshtml`: İşveren paneli layout
- `Views/Shared/_CandidateLayout.cshtml`: Aday paneli layout
- `Service/GeminiAIService.cs`: AI analiz servisi
- `Service/PdfService.cs`: CV/PDF metin çıkarımı
- `Context/MyContext.cs`: EF Core DbContext
- `Data/DbSeeder.cs`: Rol ve örnek kullanıcı seed işlemleri

## Kurulum

### 1) Gereksinimler

- .NET SDK 9.0+
- SQL Server

### 2) Bağlantı ve ayarlar

`appsettings.json` içinde aşağıdaki alanları düzenleyin:

- `ConnectionStrings:DefaultConnection`
- `GeminiApiService:BaseUrl`
- `GeminiApiService:ApiKey`

Not: Üretim ortamında API key'i doğrudan repoda tutmayın. Ortam değişkeni veya user-secrets kullanın.

### 3) Veritabanı hazırlığı

Aşağıdaki komutları proje klasöründe çalıştırın:

```bash
dotnet restore
dotnet ef database update
```

### 4) Uygulamayı başlatma

```bash
dotnet run
```

Varsayılan giriş rotası:

- `/Account/Login`

## Kullanım Akışı

### İşveren

1. Giriş yapar
2. İlan oluşturur
3. Gerekli yetenekleri ilana bağlar
4. Başvurular ekranında AI skor ve AI feedback bilgilerini görür

### Aday

1. Giriş yapar
2. İş ilanlarını listeler
3. `Başvur` butonu ile modal açar
4. CV yükler ve başvuruyu gönderir
5. Başvuru sonucu işveren ekranında AI değerlendirme ile görünür

## AI Değerlendirme Süreci

1. Aday CV dosyası yüklenir
2. CV metni `PdfService` ile çıkarılır
3. `GeminiAIService` job açıklaması + başlık + yetenekler ile analiz çağrısı yapar
4. Sonuç olarak:
   - `AI_Score`
   - `AI_Feedback`
   başvuru kaydına yazılır

## Güvenlik ve Notlar

- Controller seviyesinde `[Authorize(Roles = ...)]` kullanılır.
- Başvurularda anti-forgery token uygulanır.
- Aynı ilana tekrar başvuru engellenir.
- AI servis çağrısı başarısız olduğunda kullanıcıya hata mesajı döner.

## Geliştirme Notları

- Yeni migration oluşturma:

```bash
dotnet ef migrations add <MigrationName>
```

- Derleme kontrolü:

```bash
dotnet build
```

## Yol Haritası (Öneri)

- Başvuru filtreleme/sıralama (pozisyon, skor aralığı, tarih)
- CV dosya tip ve boyut validasyonunu sunucu tarafında sertleştirme
- AI yanıtlarını detaylandırma (eksik yetenekler, öneriler)
- Logging ve hata izleme altyapısı (Serilog, Application Insights vb.)

---

Geliştirme sırasında hızlı kontrol için uygulama içindeki layout'lar ve panel akışları referans alınabilir:

- İşveren: `Dashboard`, `Jobs`, `Skill`, `Application`
- Aday: `CandidateDashboard`, `CandidateJobs`, `CandidateApplications`
