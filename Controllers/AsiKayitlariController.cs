using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize]
public class AsiKayitlariController : Controller
{
    private readonly ApplicationDbContext _context;

    public AsiKayitlariController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? arama)
    {
        var sorgu = _context.AsiKayitlari.Include(a => a.EvcilHayvan).AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sorgu = sorgu.Where(a => a.AsiAdi.Contains(arama) || (a.EvcilHayvan != null && a.EvcilHayvan.Ad.Contains(arama)));
        }

        ViewBag.Arama = arama;
        return View(await sorgu.OrderByDescending(a => a.YapildigiTarih).ToListAsync());
    }

    [Authorize(Roles = "Admin,Veteriner")]
    public IActionResult Create()
    {
        ViewData["EvcilHayvanId"] = new SelectList(_context.EvcilHayvanlar, "Id", "Ad");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Create(AsiKaydi asiKaydi)
    {
        if (ModelState.IsValid)
        {
            _context.Add(asiKaydi);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Aşı kaydı başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["EvcilHayvanId"] = new SelectList(_context.EvcilHayvanlar, "Id", "Ad", asiKaydi.EvcilHayvanId);
        return View(asiKaydi);
    }

    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var asiKaydi = await _context.AsiKayitlari.FindAsync(id);
        if (asiKaydi == null) return NotFound();

        ViewData["EvcilHayvanId"] = new SelectList(_context.EvcilHayvanlar, "Id", "Ad", asiKaydi.EvcilHayvanId);
        return View(asiKaydi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Edit(int id, AsiKaydi asiKaydi)
    {
        if (id != asiKaydi.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(asiKaydi);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["EvcilHayvanId"] = new SelectList(_context.EvcilHayvanlar, "Id", "Ad", asiKaydi.EvcilHayvanId);
        return View(asiKaydi);
    }

    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var asiKaydi = await _context.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(m => m.Id == id);
        if (asiKaydi == null) return NotFound();
        return View(asiKaydi);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var asiKaydi = await _context.AsiKayitlari.FindAsync(id);
        if (asiKaydi != null)
        {
            _context.AsiKayitlari.Remove(asiKaydi);
            await _context.SaveChangesAsync();
            TempData["Basari"] = "Aşı kaydı silindi.";
        }
        return RedirectToAction(nameof(Index));
    }
}
