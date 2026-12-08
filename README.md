# WEB-VETERINER-PROJESI(ManusVet)

Öğrenci Numarası: B241210009
Ad Soyad: Ahmet Efe Topçu
Ders Grubu: 1-b
GitHub Deposu: https://github.com/GameSwitchZ/WEB-VETERINER-PROJESI

## 1. Proje Hakkında

ManusVet, veteriner kliniklerinin hizmetlerini, veteriner hekimlerini, evcil hayvan kayıtlarını, aşı geçmişlerini ve randevu işlemlerini yönetmek amacıyla geliştirilen web tabanlı bir Veteriner Kliniği Randevu ve Hasta Takip Sistemi'dir.

Projenin temel amacı, hayvan sahiplerinin evcil hayvanlarına ait sağlık bilgilerini takip edebilmelerini ve veteriner kliniklerinden çevrim içi randevu alabilmelerini sağlamaktır. Aynı zamanda veteriner hekimlerin ve yöneticilerin klinik işlemlerini merkezi bir sistem üzerinden yönetebilmesi hedeflenmektedir.

Proje kapsamında ayrıca REST API ve Model Context Protocol (MCP) entegrasyonu gerçekleştirilerek uygulamanın yapay zekâ asistanlarıyla etkileşim kurabilmesi amaçlanmaktadır.

## 2. Kullanılacak Teknolojiler

Projede aşağıdaki teknolojilerin kullanılması planlanmaktadır:

- **Programlama Dili:** C#
- **Web Framework:** ASP.NET Core MVC (.NET 10)
- **Veritabanı:** SQLite
- **ORM:** Entity Framework Core
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **API:** ASP.NET Core Web API, REST ve LINQ
- **Yapay Zekâ Entegrasyonu:** Model Context Protocol (MCP)
- **Ön Yüz:** HTML5, CSS3, JavaScript
- **CSS Framework:** Bootstrap 5
- **Geliştirme Ortamı:** Visual Studio 2026 Community

## 3. Sistemin Temel Özellikleri

Projenin tamamlanmasıyla aşağıdaki özelliklerin sunulması hedeflenmektedir:

- Veteriner kliniklerinin ve sundukları hizmetlerin yönetilmesi.
- Veteriner hekimlerin ve uzmanlık alanlarının tanımlanması.
- Hayvan sahiplerinin sisteme kayıt olabilmesi.
- Bir kullanıcıya birden fazla evcil hayvan kaydedilebilmesi.
- Evcil hayvanların sağlık ve aşı geçmişlerinin takip edilmesi.
- Veteriner hekimlerin muayene notları oluşturabilmesi.
- Uygun hekim ve saat seçilerek randevu oluşturulabilmesi.
- Randevuların onaylanması veya reddedilmesi.
- REST API üzerinden verilerin filtrelenerek sunulması.
- MCP araçları aracılığıyla yapay zekâ asistanlarının uygulamayla etkileşim kurabilmesi.

## 4. Kullanıcı Rolleri

Sistemde üç temel kullanıcı rolü bulunması planlanmaktadır:

- **Admin:** Sistem yönetimi ve genel kontrol işlemlerinden sorumludur.(Şimdilik Sadece Ben)
- **Veteriner:** Kendisine ait randevuları yönetebilir, onaylayabilir veya reddedebilir ve muayene notları girebilir.
- **Üye (Hayvan Sahibi):** Evcil hayvanlarını kaydedebilir, sağlık bilgilerini takip edebilir ve randevu oluşturabilir.

## 5. Proje Geliştirme Süreci

Proje, ASP.NET Core MVC mimarisi kullanılarak aşamalı olarak geliştirilmektedir. Geliştirme sürecinde Git ve GitHub kullanılarak yapılan çalışmalar düzenli commit işlemleriyle takip edilmektedir.

Proje tamamlandığında bu bölüm; veritabanı modeli, uygulama ekranları, REST API uçları, örnek istek ve cevaplar ile MCP araçlarının kullanım örneklerini içerecek şekilde genişletilecektir.