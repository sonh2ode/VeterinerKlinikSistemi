using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;
namespace VeterinerKlinikSistemi.Controllers;
public class VeterinerlerController : Controller {
    private readonly ApplicationDbContext _c;
    public VeterinerlerController(ApplicationDbContext c) => _c = c;
    public async Task<IActionResult> Index() => View(await _c.Veterinerler.ToListAsync());
    [Authorize(Roles = "Admin")] public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")] public async Task<IActionResult> Create(Veteriner m) { if (!ModelState.IsValid) return View(m); _c.Add(m); await _c.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [Authorize(Roles = "Admin")] public async Task<IActionResult> Edit(int? id) => id == null ? NotFound() : View(await _c.Veterinerler.FindAsync(id));
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")] public async Task<IActionResult> Edit(int id, Veteriner m) { if (id != m.Id) return NotFound(); if (!ModelState.IsValid) return View(m); _c.Update(m); await _c.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [Authorize(Roles = "Admin")] public async Task<IActionResult> Delete(int? id) => id == null ? NotFound() : View(await _c.Veterinerler.FindAsync(id));
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")] public async Task<IActionResult> DeleteConfirmed(int id) { var x = await _c.Veterinerler.FindAsync(id); if (x != null) { _c.Veterinerler.Remove(x); await _c.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
