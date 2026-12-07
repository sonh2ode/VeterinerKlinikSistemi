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

        string[] roller = { "Admin", "Uye" };
        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        string adminEmail = "admin@pativet.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var sonuc = await userManager.CreateAsync(adminUser, "Admin123!");
            if (sonuc.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        if (!context.Hizmetler.Any())
        {
            context.Hizmetler.AddRange(
                new Hizmet { Ad = "Genel Klinik Muayene", Aciklama = "Detaylı fiziksel kontrol, ateş ölçümü ve genel sağlık taraması", Ucret = 600 },
                new Hizmet { Ad = "Karma Aşı Uygulaması", Aciklama = "Kedi ve köpekler için yıllık koruyucu karma aşı paketi", Ucret = 850 },
                new Hizmet { Ad = "İç ve Dış Parazit Uygulaması", Aciklama = "Damla ve tablet formunda koruyucu parazit tedavisi", Ucret = 450 },
                new Hizmet { Ad = "Diş Taşı Temizliği", Aciklama = "Ultrasonik cihaz ile ağrısız diş ve diş eti bakımı", Ucret = 1500 },
                new Hizmet { Ad = "Mikroçip ve Pasaport Kaydı", Aciklama = "Bakanlık onaylı mikroçip takılması ve kimliklendirme", Ucret = 750 }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Veterinerler.Any())
        {
            context.Veterinerler.AddRange(
                new Veteriner { AdSoyad = "Vet. Hek. Ahmet Yılmaz", UzmanlikAlani = "Cerrahi ve Ortopedi", Telefon = "0532 111 22 33" },
                new Veteriner { AdSoyad = "Vet. Hek. Zeynep Kaya", UzmanlikAlani = "İç Hastalıkları ve Dahiliye", Telefon = "0533 222 33 44" },
                new Veteriner { AdSoyad = "Vet. Hek. Mehmet Demir", UzmanlikAlani = "Aşı, Parazit ve Koruyucu Hekimlik", Telefon = "0534 333 44 55" },
                new Veteriner { AdSoyad = "Vet. Hek. Elif Arslan", UzmanlikAlani = "Egzotik Hayvanlar ve Dermatoloji", Telefon = "0535 444 55 66" }
            );
            await context.SaveChangesAsync();
        }

        if (!context.EvcilHayvanlar.Any())
        {
            context.EvcilHayvanlar.AddRange(
                new EvcilHayvan { Ad = "Pamuk", Tur = "Kedi", Cins = "Scottish Fold", Yas = 2, SahipAdSoyad = "Ayşe Demir" },
                new EvcilHayvan { Ad = "Karabaş", Tur = "Köpek", Cins = "Golden Retriever", Yas = 4, SahipAdSoyad = "Caner Öztürk" }
            );
            await context.SaveChangesAsync();
        }
    }
}
