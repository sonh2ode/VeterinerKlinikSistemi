using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize]
public class RandevularController : Controller
{
    private readonly ApplicationDbContext _c;
    public RandevularController(ApplicationDbContext c) => _c = c;

    private void Doldur(Randevu? r = null)
    {
        ViewData["EvcilHayvanId"] = new SelectList(_c.EvcilHayvanlar, "Id", "Ad", r?.EvcilHayvanId);
        ViewData["VeterinerId"] = new SelectList(_c.Veterinerler, "Id", "AdSoyad", r?.VeterinerId);
        ViewData["HizmetId"] = new SelectList(_c.Hizmetler, "Id", "Ad", r?.HizmetId);
    }

    public async Task<IActionResult> Index(int? veterinerId, string? arama)
    {
        ViewBag.Veterinerler = new SelectList(await _c.Veterinerler.ToListAsync(), "Id", "AdSoyad", veterinerId);
        ViewBag.Arama = arama;

        var sorgu = _c.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (veterinerId.HasValue)
            sorgu = sorgu.Where(r => r.VeterinerId == veterinerId.Value);

        if (!string.IsNullOrWhiteSpace(arama))
            sorgu = sorgu.Where(r => r.EvcilHayvan!.Ad.Contains(arama) || r.EvcilHayvan.SahipAdSoyad.Contains(arama));

        var liste = await sorgu.OrderByDescending(r => r.RandevuTarihi).ToListAsync();
        return View(liste);
    }

    public IActionResult Create() { Doldur(); return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Randevu r)
    {
        if (await _c.Randevular.AnyAsync(x => x.VeterinerId == r.VeterinerId && x.RandevuTarihi == r.RandevuTarihi))
            ModelState.AddModelError("", "Bu veterinerin seçilen saatte başka randevusu var!");

        if (ModelState.IsValid)
        {
            _c.Add(r);
            await _c.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        Doldur(r);
        return View(r);
    }

    public async Task<IActionResult> Delete(int? id) => id == null ? NotFound() : View(await _c.Randevular.Include(r => r.EvcilHayvan).Include(r => r.Veteriner).FirstOrDefaultAsync(m => m.Id == id));

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var x = await _c.Randevular.FindAsync(id);
        if (x != null) { _c.Randevular.Remove(x); await _c.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
