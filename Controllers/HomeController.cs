using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.VeterinerSayisi = await _context.Veterinerler.CountAsync();
        ViewBag.HizmetSayisi = await _context.Hizmetler.CountAsync();
        ViewBag.HayvanSayisi = await _context.EvcilHayvanlar.CountAsync();
        ViewBag.RandevuSayisi = await _context.Randevular.CountAsync();
        ViewBag.Hizmetler = await _context.Hizmetler.Take(4).ToListAsync();
        return View();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Route("Home/SayfaBulunamadi")]
    public IActionResult SayfaBulunamadi()
    {
        Response.StatusCode = 404;
        return View();
    }
}

