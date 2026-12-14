using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;

namespace VeterinerKlinikSistemi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class KlinikApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public KlinikApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/KlinikApi/veterinerler?uzmanlik=Cerrah
    [HttpGet("veterinerler")]
    public async Task<IActionResult> GetVeterinerler([FromQuery] string? uzmanlik)
    {
        var sorgu = _context.Veterinerler.AsQueryable();

        if (!string.IsNullOrWhiteSpace(uzmanlik))
            sorgu = sorgu.Where(v => v.UzmanlikAlani.Contains(uzmanlik));

        var sonuc = await sorgu
            .Select(v => new
            {
                v.Id,
                v.AdSoyad,
                Uzmanlik = v.UzmanlikAlani,
                v.Telefon,
                ToplamRandevuSayisi = _context.Randevular.Count(r => r.VeterinerId == v.Id)
            })
            .ToListAsync();

        return Ok(sonuc);
    }

    // GET: api/KlinikApi/hizmetler?maxUcret=500
    [HttpGet("hizmetler")]
    public async Task<IActionResult> GetHizmetler([FromQuery] decimal? maxUcret)
    {
        var sorgu = _context.Hizmetler.AsQueryable();

        if (maxUcret.HasValue)
            sorgu = sorgu.Where(h => h.Ucret <= maxUcret.Value);

        var sonuc = await sorgu
            .OrderBy(h => h.Ucret)
            .Select(h => new
            {
                h.Id,
                h.Ad,
                h.Aciklama,
                h.Ucret
            })
            .ToListAsync();

        return Ok(sonuc);
    }

    // GET: api/KlinikApi/randevular?tarih=2026-12-15
    [HttpGet("randevular")]
    public async Task<IActionResult> GetRandevular([FromQuery] DateTime? tarih)
    {
        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (tarih.HasValue)
            sorgu = sorgu.Where(r => r.RandevuTarihi.Date == tarih.Value.Date);

        var sonuc = await sorgu
            .OrderByDescending(r => r.RandevuTarihi)
            .Select(r => new
            {
                r.Id,
                TarihSaat = r.RandevuTarihi.ToString("yyyy-MM-dd HH:mm"),
                HastaAdi = r.EvcilHayvan != null ? r.EvcilHayvan.Ad : "-",
                HastaTuru = r.EvcilHayvan != null ? r.EvcilHayvan.Tur : "-",
                Sahip = r.EvcilHayvan != null ? r.EvcilHayvan.SahipAdSoyad : "-",
                Veteriner = r.Veteriner != null ? r.Veteriner.AdSoyad : "-",
                Hizmet = r.Hizmet != null ? r.Hizmet.Ad : "-",
                Ucret = r.Hizmet != null ? r.Hizmet.Ucret : 0
            })
            .ToListAsync();

        return Ok(sonuc);
    }

    // GET: api/KlinikApi/ozet
    [HttpGet("ozet")]
    public async Task<IActionResult> GetKlinikOzeti()
    {
        var ozet = new
        {
            KlinikAdi = "PatiVet Veteriner Kliniği",
            SorguZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
            ToplamVeteriner = await _context.Veterinerler.CountAsync(),
            ToplamHizmet = await _context.Hizmetler.CountAsync(),
            ToplamHasta = await _context.EvcilHayvanlar.CountAsync(),
            ToplamRandevu = await _context.Randevular.CountAsync(),
            GelecekRandevu = await _context.Randevular.CountAsync(r => r.RandevuTarihi >= DateTime.Now)
        };

        return Ok(ozet);
    }
}
