using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize]
public class EvcilHayvanlarController : Controller
{
    private readonly ApplicationDbContext _c;
    public EvcilHayvanlarController(ApplicationDbContext c) => _c = c;

    public async Task<IActionResult> Index(string? tur, string? arama)
    {
        ViewBag.Tur = tur;
        ViewBag.Arama = arama;

        var liste = await _c.EvcilHayvanlar.ToListAsync();

        if (!string.IsNullOrWhiteSpace(tur))
        {
            liste = liste.Where(h => string.Equals(h.Tur?.Trim(), tur.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var q = arama.Trim();
            liste = liste.Where(h =>
                (h.Ad != null && h.Ad.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                (h.SahipAdSoyad != null && h.SahipAdSoyad.Contains(q, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }

        return View(liste);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EvcilHayvan m)
    {
        ModelState.Remove("Randevular");
        if (!ModelState.IsValid) return View(m);
        _c.Add(m);
        await _c.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id) => id == null ? NotFound() : View(await _c.EvcilHayvanlar.FindAsync(id));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EvcilHayvan m)
    {
        if (id != m.Id) return NotFound();
        ModelState.Remove("Randevular");
        if (!ModelState.IsValid) return View(m);
        _c.Update(m);
        await _c.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id) => id == null ? NotFound() : View(await _c.EvcilHayvanlar.FindAsync(id));

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var x = await _c.EvcilHayvanlar.FindAsync(id);
        if (x != null) { _c.EvcilHayvanlar.Remove(x); await _c.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
