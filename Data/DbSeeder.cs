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

        // Bozuk karakterli eski kayit varsa duzelt
        var eskiHayvanlar = context.EvcilHayvanlar.ToList();
        foreach (var h in eskiHayvanlar)
        {
            if (h.Tur.Contains("pek")) h.Tur = "Köpek";
            if (h.Tur.Contains("Ku")) h.Tur = "Kuş";
        }
        if (eskiHayvanlar.Any()) await context.SaveChangesAsync();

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
