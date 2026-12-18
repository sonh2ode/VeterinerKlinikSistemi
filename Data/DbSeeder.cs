using Microsoft.AspNetCore.Identity;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Data;

public static class DbSeeder
{
    public static async Task RolVeAdminOlusturAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // 3 zorunlu rol: Admin, Veteriner, Uye
        string[] roller = { "Admin", "Veteriner", "Uye" };
        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // 1. Admin (Yönerge formatı: b241200069@sakarya.edu.tr / sau)
        // Kendi öğrenci numaranı buraya yazmayı unutma!
        await KullaniciOlusturAsync(userManager, "b241200069@sakarya.edu.tr", "sau", "Admin");

        // Mevcut demo Admin hesabı (geriye dönük uyumluluk için)
        await KullaniciOlusturAsync(userManager, "admin@pativet.com", "Admin123!", "Admin");

        // 2. Örnek Veteriner hesabı
        await KullaniciOlusturAsync(userManager, "veteriner@pativet.com", "Vet123!", "Veteriner");

        if (!context.Veterinerler.Any())
        {
            context.Veterinerler.AddRange(
                new Veteriner { AdSoyad = "Dr. Selin Yılmaz", UzmanlikAlani = "Kedi ve Köpek İç Hastalıkları", Telefon = "0532 111 22 33" },
                new Veteriner { AdSoyad = "Dr. Mert Karahan", UzmanlikAlani = "Cerrahi ve Ortopedi", Telefon = "0533 444 55 66" },
                new Veteriner { AdSoyad = "Dr. Zeynep Aydın", UzmanlikAlani = "Aşılama ve Koruyucu Hekimlik", Telefon = "0535 777 88 99" }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Hizmetler.Any())
        {
            context.Hizmetler.AddRange(
                new Hizmet { Ad = "Genel Muayene", Aciklama = "Kapsamlı fiziksel muayene ve sağlık taraması", Ucret = 600 },
                new Hizmet { Ad = "Karma Aşı Uygulaması", Aciklama = "Yıllık koruyucu karma aşı ve karnesi", Ucret = 850 },
                new Hizmet { Ad = "Diş Taşı Temizliği", Aciklama = "Ultrasonik cihaz ile ağız ve diş bakımı", Ucret = 1500 },
                new Hizmet { Ad = "Mikroçip ve Pasaport", Aciklama = "Uluslararası evcil hayvan kimliklendirme", Ucret = 750 }
            );
            await context.SaveChangesAsync();
        }

        if (!context.EvcilHayvanlar.Any())
        {
            context.EvcilHayvanlar.AddRange(
                new EvcilHayvan { Ad = "Pamuk", Tur = "Kedi", Cins = "Scottish Fold", Yas = 2, SahipAdSoyad = "Ayşe Demir", SahipTelefon = "0541 222 33 44" },
                new EvcilHayvan { Ad = "Karamel", Tur = "Köpek", Cins = "Golden Retriever", Yas = 4, SahipAdSoyad = "Burak Kaya", SahipTelefon = "0542 333 44 55" },
                new EvcilHayvan { Ad = "Boncuk", Tur = "Kuş", Cins = "Muhabbet Kuşu", Yas = 1, SahipAdSoyad = "Elif Şahin", SahipTelefon = "0543 444 55 66" }
            );
            await context.SaveChangesAsync();
        }
    }

    private static async Task KullaniciOlusturAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string sifre,
        string rol)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var createResult = await userManager.CreateAsync(user, sifre);
            if (!createResult.Succeeded) return;
        }
        else
        {
            user.UserName = email;
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            await userManager.ResetPasswordAsync(user, token, sifre);
        }

        if (!await userManager.IsInRoleAsync(user, rol))
        {
            await userManager.AddToRoleAsync(user, rol);
        }
    }
}



