# PatiVet - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

Bu proje, **Sakarya Üniversitesi – ISE309 Web Programlama (1. Öğretim A Grubu)** dersi kapsamında **ASP.NET Core MVC**, **Entity Framework Core**, **ASP.NET Core Identity**, **SQL Server LocalDB** ve **MCP (Model Context Protocol)** kullanılarak geliştirilmiştir.

## Öğrenci Bilgileri
* **Ad Soyad:** Sonay Sude Savcı
* **Öğrenci No:** b241200069
* **Ders / Grup:** ISE309 Web Programlama – 1. Öğretim A Grubu

## Öne Çıkan Özellikler
* **3 Rol Bazlı Yetkilendirme:** `Admin`, `Veteriner` ve `Uye` rolleri ile sayfa ve işlem kısıtlamaları.
* **Otomatik Başlangıç Verileri (DbSeeder):** Roller, Admin ve Veteriner hesapları, örnek veterinerler, hizmetler ve ilaçlar uygulama açılışında otomatik oluşturulur.
* **Çakışma Kontrollü Randevu ve Muayene Takibi:** Mükerrer ve geçmiş tarihli randevu engelleme, randevu `Durum` ve `MuayeneNotu` takibi.
* **Aşı Kayıtları Modülü:** Yalnızca `Veteriner` rolüne özel aşı kayıtları CRUD yönetimi.
* **Ortak Servis Katmanı (`KlinikServisi`) ve REST API:** MVC, REST API (`/api/KlinikApi/ozet`) ve MCP araçları ortak servis katmanı üzerinden çalışır.
* **MCP Sunucusu (`/mcp`):** Yapay zekâ asistanlarının çağırabileceği `uygun_saatler`, `asi_takvimi` ve `randevu_olustur` araçları.
* **Form Doğrulamaları ve Bildirimler:** DataAnnotations ile Türkçe doğrulama mesajları, özel 404 sayfası ve TempData bildirimleri.

## Kullanılan Teknolojiler
* .NET Core MVC, C#, LINQ, REST API
* Entity Framework Core, SQL Server LocalDB
* ASP.NET Core Identity
* ModelContextProtocol.AspNetCore (MCP Sunucusu)
* Razor Views, Bootstrap 5, jQuery Validation

## Varsayılan Giriş Bilgileri
* **Admin:** `b241200069@sakarya.edu.tr` / Şifre: `sau`
* **Veteriner:** `veteriner@pativet.com` / Şifre: `Vet123!`
* **Üye:** Kayıt Ol sayfasından yeni kullanıcı oluşturulabilir (otomatik `Uye` rolü atanır).
