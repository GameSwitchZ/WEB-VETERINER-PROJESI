# ManusVet – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci Numarası:** B241210009  
**Ad Soyad:** Ahmet Efe Topçu  
**Ders Grubu:** 1-B  
**GitHub Deposu:** [WEB-VETERINER-PROJESI](https://github.com/GameSwitchZ/WEB-VETERINER-PROJESI)

---

## 1. Proje Hakkında

ManusVet, veteriner kliniklerinin hizmetlerini, veteriner hekimlerini, evcil hayvan kayıtlarını, aşı geçmişlerini ve randevu işlemlerini yönetmek amacıyla geliştirilmiş web tabanlı bir Veteriner Kliniği Randevu ve Hasta Takip Sistemi'dir.

Projenin temel amacı, hayvan sahiplerinin evcil hayvanlarına ait sağlık bilgilerini takip edebilmelerini ve veteriner kliniklerinden çevrim içi randevu alabilmelerini sağlamaktır. Aynı zamanda veteriner hekimlerin ve yöneticilerin klinik işlemlerini merkezi bir sistem üzerinden yönetebilmesi hedeflenmiştir.

Proje kapsamında REST API ve Model Context Protocol (MCP) entegrasyonu da gerçekleştirilmiştir. Böylece uygulamanın yapay zekâ asistanlarıyla iletişim kurabilmesi ve belirli işlemlerin doğal dil aracılığıyla gerçekleştirilebilmesi sağlanmıştır.

## 2. Kullanılan Teknolojiler

Projede aşağıdaki teknolojiler kullanılmıştır:

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama programlama dili |
| ASP.NET Core MVC (.NET 10) | Web uygulaması mimarisi |
| SQLite | İlişkisel veritabanı |
| Entity Framework Core | ORM ve veritabanı işlemleri |
| EF Core Code First / Migrations | Veritabanı modelleme ve şema yönetimi |
| ASP.NET Core Identity | Kullanıcı kayıt ve kimlik doğrulama |
| LINQ | Veritabanı sorguları |
| ASP.NET Core Web API | REST API geliştirme |
| Model Context Protocol (MCP) | Yapay zekâ asistanı entegrasyonu |
| HTML5 / CSS3 / JavaScript | Ön yüz geliştirme |
| Bootstrap 5 | Responsive arayüz tasarımı |
| Visual Studio 2026 Community | Geliştirme ortamı |
| Git / GitHub | Sürüm kontrolü ve proje takibi |

## 3. Sistemin Temel Özellikleri

ManusVet aşağıdaki işlevleri sunmaktadır:

- Veteriner kliniklerinin yönetilmesi.
- Kliniklere bağlı veteriner hekimlerin tanımlanması.
- Klinik hizmetlerinin oluşturulması ve yönetilmesi.
- Kullanıcıların sisteme kayıt olabilmesi ve giriş yapabilmesi.
- Bir kullanıcıya birden fazla evcil hayvan kaydedilebilmesi.
- Evcil hayvan bilgilerinin eklenmesi, görüntülenmesi, güncellenmesi ve silinmesi.
- Evcil hayvanların aşı kayıtlarının takip edilmesi.
- Aşı kayıtlarının yönetilmesi.
- Veteriner hekimlerin muayene notları oluşturabilmesi.
- Uygun veteriner, hizmet ve saat bilgilerine göre randevu oluşturulabilmesi.
- Randevuların onaylanması veya reddedilmesi.
- Tamamlanan randevuların takip edilmesi.
- REST API üzerinden uygun randevu saatlerinin sorgulanması.
- MCP araçları aracılığıyla yapay zekâ asistanlarıyla etkileşim kurulabilmesi.

## 4. Kullanıcı Rolleri ve Yetkilendirme

Sistemde üç temel kullanıcı rolü bulunmaktadır.

### Admin (Yönetici)

- Klinik bilgilerini yönetebilir.
- Veteriner hekimleri yönetebilir.
- Klinik hizmetlerini yönetebilir.
- Sistemdeki kullanıcı ve randevu işlemlerini yönetebilir.
- Yönetim paneli üzerinden ilgili işlemlere erişebilir.

### Veteriner (Veteriner Hekim)

- Kendisine ait randevuları görüntüleyebilir.
- Randevuları onaylayabilir veya reddedebilir.
- Tamamlanan randevular için muayene notları oluşturabilir.
- Yetkisi kapsamındaki evcil hayvanların aşı kayıtlarını yönetebilir.

### Üye (Hayvan Sahibi)

- Sisteme kayıt olabilir ve giriş yapabilir.
- Kendi evcil hayvanlarını kaydedebilir.
- Kendi evcil hayvanlarının bilgilerini görüntüleyebilir ve güncelleyebilir.
- Evcil hayvanlarının aşı geçmişini takip edebilir.
- Randevu oluşturabilir ve kendi randevularını görüntüleyebilir.

**Güvenlik:** ASP.NET Core Identity ve rol tabanlı yetkilendirme kullanılmıştır. Kullanıcıların başka kullanıcılara ait evcil hayvan ve randevu bilgilerine doğrudan URL veya kayıt numarası değiştirerek erişmesi engellenmiştir.

## 5. Veritabanı Tasarımı

Projede SQLite veritabanı ve Entity Framework Core Code First yaklaşımı kullanılmıştır. Veritabanı tabloları C# modelleri üzerinden oluşturulmuş ve Migration işlemleriyle yönetilmiştir.

Sistemin temel veri modelleri şunlardır:

- **ApplicationUser:** Sistemdeki kullanıcı hesapları ve Identity bilgileri.
- **Clinic:** Veteriner kliniklerine ait bilgiler.
- **Veterinarian:** Veteriner hekim bilgileri ve çalışma saatleri.
- **ClinicService:** Kliniklerde sunulan hizmetler.
- **Pet:** Kullanıcılara ait evcil hayvan kayıtları.
- **Appointment:** Randevu bilgileri ve randevu durumları.
- **VaccinationRecord:** Evcil hayvanların aşı kayıtları.
- **VetNote:** Veteriner hekimlerin muayene notları.

### 5.1. Varlık İlişki Diyagramı (ER Diyagramı)

Aşağıdaki diyagram sistemin temel varlıkları arasındaki ilişkileri göstermektedir.

```mermaid
erDiagram
    ApplicationUser ||--o{ Pet : owns
    Clinic ||--o{ Veterinarian : employs
    Clinic ||--o{ ClinicService : offers
    Pet ||--o{ Appointment : has
    Veterinarian ||--o{ Appointment : handles
    ClinicService ||--o{ Appointment : selected_for
    Pet ||--o{ VaccinationRecord : has
    Appointment ||--o| VetNote : receives
```

## 6. Kurulum ve Çalıştırma

Projeyi yerel bilgisayarda çalıştırmak için aşağıdaki adımlar izlenmelidir.

### 6.1. Gereksinimler

- .NET 10 SDK
- Visual Studio 2026 Community veya uyumlu bir .NET geliştirme ortamı
- Git
- Entity Framework Core CLI aracı

### 6.2. Projeyi Klonlama

Terminal üzerinden aşağıdaki komut çalıştırılır:

```bash
git clone https://github.com/GameSwitchZ/WEB-VETERINER-PROJESI.git
```

Ardından klonlanan proje klasörü açılır ve `.csproj` dosyasının bulunduğu dizine geçilir.

### 6.3. Bağımlılıkların Yüklenmesi

```bash
dotnet restore
```

EF Core CLI aracı kurulu değilse:

```bash
dotnet tool install --global dotnet-ef
```

### 6.4. Gizli Ayarların Yapılandırılması

Yönetici hesabı ve MCP kimlik doğrulama bilgileri güvenli şekilde User Secrets veya uygun ortam değişkenleri üzerinden yapılandırılmalıdır.

Ödev kapsamında kullanılan yönetici hesabı bilgileri:

- **E-posta:** efe.topcu@ogr.sakarya.edu.tr
- **Başlangıç parolası:** sau

MCP bağlantısı için gerekli API token ve kullanıcı bilgileri de uygulamanın gizli ayarlarında tanımlanmalıdır. Gerçek token değerleri GitHub deposuna eklenmemelidir.

### 6.5. Veritabanının Oluşturulması

Migration işlemlerini uygulamak için:

```bash
dotnet ef database update
```

Bu işlem SQLite veritabanını oluşturur veya mevcut veritabanını son Migration sürümüne günceller.

### 6.6. Uygulamanın Çalıştırılması

```bash
dotnet run
```

Uygulama başlatıldıktan sonra terminalde belirtilen yerel adres üzerinden web arayüzüne erişilebilir.

HTTPS geliştirme sertifikası gerekli olduğunda:

```bash
dotnet dev-certs https --trust
```

## 7. REST API

ManusVet içerisinde ASP.NET Core Web API kullanılarak uygun randevu saatlerinin sorgulanmasını sağlayan bir REST API geliştirilmiştir.

### 7.1. Uygun Randevu Saatlerini Sorgulama

**Endpoint:**

```http
GET /api/appointments/available?serviceId=1&date=2026-12-20
```

**Parametreler:**

| Parametre | Açıklama |
|---|---|
| serviceId | Sorgulanacak hizmetin kimliği |
| date | Randevu için sorgulanacak tarih |

API, ilgili hizmet ve tarih için uygun randevu saatlerini LINQ sorguları ve ortak servis katmanı üzerinden belirleyerek DTO aracılığıyla JSON formatında döndürür.

**Örnek istek:**

```bash
curl "https://localhost:7104/api/appointments/available?serviceId=1&date=2026-12-20"
```

**Kullanılan HTTP durum kodları:**

| HTTP Kodu | Açıklama |
|---|---|
| 200 OK | Uygun saatler başarıyla sorgulandı. |
| 400 Bad Request | Geçersiz veya eksik parametre gönderildi. |
| 404 Not Found | İlgili hizmet veya kaynak bulunamadı. |

API endpoint'i yetkilendirme koruması altındadır.

## 8. Model Context Protocol (MCP) Entegrasyonu

ManusVet projesinin önemli özelliklerinden biri Model Context Protocol (MCP) entegrasyonudur.

MCP sayesinde yapay zekâ asistanlarının ManusVet uygulamasındaki belirli işlevlere erişebilmesi sağlanmıştır. MCP sunucusu ASP.NET Core uygulaması içerisinde çalışmaktadır.

MCP sunucusu HTTP transport üzerinden `/mcp` endpoint'i ile hizmet vermektedir.

### 8.1. Geliştirilen MCP Araçları

Projede üç adet MCP aracı geliştirilmiştir.

| Araç | Açıklama |
|---|---|
| `get_available_slots` | Belirli bir hizmet ve tarih için uygun randevu saatlerini sorgular. |
| `get_vaccination_schedule` | İlgili evcil hayvana ait aşı takvimini ve kayıtlarını görüntüler. |
| `create_appointment` | Yetkili hayvan sahibi adına yeni randevu oluşturur. |

### 8.2. MCP Güvenliği

- MCP endpoint'i yetkilendirme koruması altındadır.
- Bearer Token tabanlı kimlik doğrulama uygulanmıştır.
- Token ve bağlantı bilgileri User Secrets ve ortam değişkenleri üzerinden yönetilmektedir.
- Randevu oluşturma işlemi yalnızca uygun kullanıcı rolü tarafından gerçekleştirilebilir.
- Aşı takvimi sorgularında kullanıcı yetkileri ve veri sahipliği kontrol edilir.
- MCP araçları MVC tarafında kullanılan ortak servis katmanından yararlanır.

### 8.3. Yapay Zekâ Masaüstü İstemcisi ile Entegrasyon

MCP sunucusu Visual Studio Code ve GitHub Copilot Agent üzerinden yapılandırılmıştır.

Yapılandırma sonrasında yapay zekâ asistanı ManusVet MCP sunucusundaki üç aracı keşfedebilmekte ve çağırabilmektedir.

Bu entegrasyon sayesinde:

- Belirli bir tarih ve hizmet için uygun randevu saatleri sorgulanabilmektedir.
- Evcil hayvanların aşı takvimleri görüntülenebilmektedir.
- Hayvan sahibi adına randevu oluşturulabilmektedir.

Böylece ManusVet yalnızca klasik bir web uygulaması olarak kalmayıp yapay zekâ destekli araçlarla etkileşim kurabilen bir sisteme dönüştürülmüştür.

## 9. Uygulama Ekran Görüntüleri

Bu bölümde uygulamanın temel ekranlarına ait görüntüler yer almaktadır.

Ekran görüntüleri GitHub deposunda `docs/screenshots` klasöründe tutulmalıdır.

Aşağıdaki başlıklara uygun ekran görüntüleri eklenmelidir:

| Görüntü | Dosya adı önerisi |
|---|---|
| Ana sayfa | `home.png` |
| Kullanıcı kayıt ve giriş ekranı | `account.png` |
| Yönetici paneli | `admin-dashboard.png` |
| Klinik yönetimi | `clinics.png` |
| Veteriner yönetimi | `veterinarians.png` |
| Hizmet yönetimi | `services.png` |
| Evcil hayvan işlemleri | `pets.png` |
| Randevu işlemleri | `appointments.png` |
| Aşı kayıtları | `vaccinations.png` |
| Muayene notları | `vet-notes.png` |
| MCP araçlarının GitHub Copilot içerisinde görünmesi | `mcp-tools.png` |
| MCP üzerinden randevu sorgulama  | `mcp-appointment.png` |
| MCP üzerinden aşı takvimi sorgulama | `mcp-vaccination.png` |
| MCP üzerinden randevu oluşturma | `mcp-create-appointment.png` |
Örnek görsel ekleme biçimi:

```markdown
![ManusVet Ana Sayfa](docs/screenshots/home.png)
```

## 10. Sürüm Kontrolü ve Geliştirme Süreci

Projenin geliştirilmesi boyunca Git ve GitHub kullanılmıştır.

Çalışmalar aşamalı olarak gerçekleştirilmiş ve her geliştirme aşaması ayrı commit işlemleriyle kayıt altına alınmıştır.

Proje geliştirme süreci toplam **12 commit** üzerinden yürütülmüştür. Commit işlemleri farklı günlerde gerçekleştirilerek geliştirme süreci düzenli biçimde takip edilmiştir.

GitHub deposu:

[https://github.com/GameSwitchZ/WEB-VETERINER-PROJESI](https://github.com/GameSwitchZ/WEB-VETERINER-PROJESI)

## 11. Sonuç

ManusVet projesi kapsamında veteriner kliniklerinin temel yönetim işlemlerini, evcil hayvan kayıtlarını, aşı takibini ve randevu süreçlerini bir araya getiren web tabanlı bir sistem geliştirilmiştir.

ASP.NET Core MVC, Entity Framework Core, SQLite ve ASP.NET Core Identity kullanılarak uygulamanın temel yazılım altyapısı oluşturulmuştur. Rol tabanlı yetkilendirme ve veri sahipliği kontrolleriyle kullanıcıların yalnızca erişim yetkisine sahip oldukları verilere ulaşmaları sağlanmıştır.

REST API aracılığıyla uygulamanın belirli verilerine programatik erişim sunulmuş, MCP entegrasyonu sayesinde de yapay zekâ asistanlarının uygulamanın işlevlerini kullanabilmesi sağlanmıştır.

Sonuç olarak ManusVet, web tabanlı veteriner kliniği yönetimini REST API ve yapay zekâ araçlarıyla destekleyen bütünleşik bir uygulama olarak tamamlanmıştır.