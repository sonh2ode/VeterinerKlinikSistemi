using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Services;

public class KlinikServisi
{
    private readonly ApplicationDbContext _context;

    public KlinikServisi(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<object> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
    {
        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null)
            return new { hata = "Belirtilen hizmet bulunamadı." };

        var veterinerler = await _context.Veterinerler.ToListAsync();
        var doluRandevular = await _context.Randevular
            .Where(r => r.RandevuTarihi.Date == tarih.Date && r.Durum != "Reddedildi")
            .ToListAsync();

        var sonuc = new List<object>();
        for (int saat = 9; saat < 17; saat++)
        {
            var slot = tarih.Date.AddHours(saat);
            var musaitHekimler = veterinerler
                .Where(v => !doluRandevular.Any(r => r.VeterinerId == v.Id && r.RandevuTarihi.Hour == saat))
                .Select(v => new { v.Id, v.AdSoyad, v.UzmanlikAlani })
                .ToList();

            if (musaitHekimler.Any())
            {
                sonuc.Add(new
                {
                    saat = slot.ToString("HH:mm"),
                    musaitHekimler
                });
            }
        }

        return new
        {
            tarih = tarih.ToString("yyyy-MM-dd"),
            hizmet = hizmet.Ad,
            uygunSaatler = sonuc
        };
    }

    public async Task<object> AsiTakvimiGetirAsync(string hayvanAdi)
    {
        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(h => h.Ad.ToLower().Contains(hayvanAdi.ToLower()));

        if (hayvan == null)
            return new { hata = $"'{hayvanAdi}' adlı evcil hayvan bulunamadı." };

        var asilar = await _context.AsiKayitlari
            .Where(a => a.EvcilHayvanId == hayvan.Id)
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new
            {
                a.AsiAdi,
                yapildigiTarih = a.YapildigiTarih.ToString("yyyy-MM-dd"),
                sonrakiDozTarihi = a.SonrakiDozTarihi.HasValue ? a.SonrakiDozTarihi.Value.ToString("yyyy-MM-dd") : "Belirtilmedi",
                a.Notlar
            })
            .ToListAsync();

        return new
        {
            evcilHayvan = hayvan.Ad,
            tur = hayvan.Tur,
            asiKayitlari = asilar
        };
    }

    public async Task<object> RandevuOlusturAsync(int evcilHayvanId, int veterinerId, int hizmetId, DateTime tarihSaat)
    {
        var cakisma = await _context.Randevular.AnyAsync(r =>
            r.VeterinerId == veterinerId &&
            r.RandevuTarihi == tarihSaat &&
            r.Durum != "Reddedildi");

        if (cakisma)
        {
            return new { basarili = false, mesaj = "Seçilen hekim bu tarih ve saatte dolu olduğu için randevu oluşturulamadı." };
        }

        var randevu = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            VeterinerId = veterinerId,
            HizmetId = hizmetId,
            RandevuTarihi = tarihSaat,
            Durum = "Bekliyor"
        };

        _context.Randevular.Add(randevu);
        await _context.SaveChangesAsync();

        return new
        {
            basarili = true,
            mesaj = "Randevu 'Bekliyor' durumunda başarıyla oluşturuldu.",
            randevuId = randevu.Id,
            durum = randevu.Durum
        };
    }
}

