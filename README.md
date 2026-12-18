# PatiVet - Veteriner Kliniği Randevu ve Hasta Takip Sistemi

* **Öğrenci No / Ad Soyad:** b241200069 - Sonay Sude Savcı
* **Ders Grubu:** ISE309 Web Programlama – 1. Öğretim A Grubu
* **GitHub Bağlantısı:** https://github.com/sonh2ode/VeterinerKlinikSistemi

---

## 1. Proje Tanıtımı
Bu proje, **Sakarya Üniversitesi – ISE309 Web Programlama** dersi kapsamında **ASP.NET Core MVC**, **Entity Framework Core**, **ASP.NET Core Identity**, **SQL Server LocalDB** ve **MCP (Model Context Protocol)** kullanılarak geliştirilmiş bir Veteriner Kliniği Randevu ve Hasta Takip Sistemidir.

* **3 Rol Bazlı Yetkilendirme:** `Admin`, `Veteriner` ve `Uye` rolleri.
* **Randevu ve Muayene Takibi:** Çakışma kontrollü randevu oluşturma, `Durum` ve `MuayeneNotu` takibi.
* **Aşı Kayıtları Modülü:** Yalnızca `Veteriner` rolüne özel aşı kayıt yönetimi.
* **Ortak Servis Katmanı (`KlinikServisi`):** MVC, REST API ve MCP sunucusu aynı iş mantığı katmanını kullanır.

### Varsayılan Giriş Bilgileri
* **Admin:** `b241200069@sakarya.edu.tr` / Şifre: `sau`
* **Veteriner:** `veteriner@pativet.com` / Şifre: `Vet123!`
* **Üye:** Kayıt Ol sayfasından yeni kullanıcı oluşturulabilir (otomatik `Uye` rolü atanır).

---

## 2. Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    AspNetUsers ||--o{ Hayvan : "sahip olur"
    Hayvan ||--o{ Randevu : "alir"
    Hayvan ||--o{ AsiKaydi : "uygulanir"
    Veteriner ||--o{ Randevu : "bakar"
    Hizmet ||--o{ Randevu : "kapsar"

    Veteriner {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        string Telefon
    }
    Hizmet {
        int Id PK
        string Ad
        decimal Ucret
        int SureDakika
    }
    Hayvan {
        int Id PK
        string Ad
        string Tur
        string Cins
        int Yas
        string SahipId FK
    }
    Randevu {
        int Id PK
        datetime TarihSaat
        string Durum
        string MuayeneNotu
        int HayvanId FK
        int VeterinerId FK
        int HizmetId FK
    }
    AsiKaydi {
        int Id PK
        string AsiAdi
        datetime UygulamaTarihi
        datetime SonrakiTarih
        int HayvanId FK
    }
```

---

## 3. REST API Uçları ve Örnek İstek / Cevap

### `GET /api/KlinikApi/ozet`
Klinikteki toplam veteriner, hizmet, hayvan ve randevu sayılarını JSON formatında döndürür.

**Örnek İstek:**
```http
GET http://localhost:5169/api/KlinikApi/ozet
Accept: application/json
```

**Örnek Cevap (200 OK):**
```json
{
  "toplamVeteriner": 3,
  "toplamHizmet": 5,
  "toplamHayvan": 4,
  "toplamRandevu": 6
}
```

---

## 4. MCP Sunucusu (`/mcp`) ve Araçları
Uygulama, `ModelContextProtocol.AspNetCore` paketi ile `/mcp` uç noktasından yapay zekâ asistanlarına aşağıdaki 3 aracı sunar:
* **`uygun_saatler`:** Seçilen veteriner ve tarih için dolu randevuları eleyerek müsait saatleri listeler.
* **`asi_takvimi`:** Evcil hayvanın geçmiş ve yaklaşan aşı tarihlerini sorgular.
* **`randevu_olustur`:** Çakışma kontrolü yaparak yeni randevu kaydı oluşturur.

---

## 5. Ekran Görüntüleri
<img width="1917" height="977" alt="image" src="https://github.com/user-attachments/assets/16dae38f-b60f-4df9-9979-be107bf4d431" />
<img width="1917" height="971" alt="image" src="https://github.com/user-attachments/assets/aa852627-0a1a-4ca7-9d01-dabadecf4484" />
<img width="1917" height="972" alt="image" src="https://github.com/user-attachments/assets/350670ef-2ea6-44b7-a9d2-bc1587b8fff0" />
<img width="1917" height="970" alt="image" src="https://github.com/user-attachments/assets/77469ae6-fbe6-41a3-ba1b-ce9ffb48ab44" />
<img width="1917" height="972" alt="image" src="https://github.com/user-attachments/assets/2ea561b7-0229-4796-a1c7-650ee4d47d47" />
<img width="1917" height="968" alt="image" src="https://github.com/user-attachments/assets/e80636ad-b970-4ba1-a5b6-cb624a4020f9" />
<img width="1917" height="955" alt="image" src="https://github.com/user-attachments/assets/e7b4ccdb-4c0f-443a-af77-c567fbbef905" />
<img width="1457" height="307" alt="image" src="https://github.com/user-attachments/assets/8f933a1f-de43-48ae-8691-f0bfff956bd5" />
<img width="1917" height="970" alt="image" src="https://github.com/user-attachments/assets/8b200e9d-9ebf-4ac5-b797-ca7cdb32de58" />








