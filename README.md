# PatiVet - Veteriner Klinigi Randevu ve Hasta Takip Sistemi

Bu proje, **Sakarya Universitesi Web Programlama** dersi kapsaminda **.NET Core MVC**, **Entity Framework Core**, **ASP.NET Core Identity** ve **SQL Server LocalDB** kullanilarak gelistirilmistir.

## One Cikan Ozellikler
- **Rol Bazli Yetkilendirme:** Admin ve Uye rolleri ile sayfa ve arayuz erisim kisitlamalari.
- **Otomatik Baslangic Verileri (DbSeeder):** Admin hesabi, roller, ornek veterinerler, hizmetler ve hastalar otomatik olusturulur.
- **Cakisma Kontrollu Randevu Sistemi:** Mukerrer ve gecmis tarihli randevulari engelleyen is kurallari.
- **CRUD ve LINQ Arama/Filtreleme:** Tum modullerde ekleme, listeleme, guncelleme, silme ve LINQ filtreleme.
- **LINQ Destekli REST API:** /api/KlinikApi/ozet ucu uzerinden JSON formatinda klinik ozeti (menu linki yalnizca Admin rolune gorunur).
- **Form Validasyonlari:** DataAnnotations ve jQuery Validation Unobtrusive ile Turkce dogrulama mesajlari.
- **Ozel 404 ve Bildirimler:** Pati temali ozel 404 sayfasi ve TempData tabanli basari/hata bildirimleri.

## Kullanilan Teknolojiler
- .NET Core MVC, C#, LINQ, REST API
- Entity Framework Core, SQL Server LocalDB
- ASP.NET Core Identity
- Razor Views, Bootstrap 5, jQuery Validation

## Varsayilan Giris Bilgileri
- **Admin:** b241200069@sakarya.edu.tr / sau
- **Uye:** Kayit ol sayfasindan yeni hesap olusturulabilir.

## Kurulum ve Calistirma
1. git clone https://github.com/sonh2ode/VeterinerKlinikSistemi.git
2. cd VeterinerKlinikSistemi
3. dotnet ef database update
4. dotnet run



