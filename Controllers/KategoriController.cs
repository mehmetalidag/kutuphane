using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kutuphane.Data;
using kutuphane.Models;

namespace kutuphane.Controllers;

public class KategoriController : Controller
{
    private readonly AppDbContext _context;

    public KategoriController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var kategoriler = await _context.Kategoriler
            .Include(k => k.Kitaplar)
            .ToListAsync();
        return View(kategoriler);
    }

    public IActionResult Olustur()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(Kategori kategori)
    {
        if (!ModelState.IsValid)
            return View(kategori);

        _context.Kategoriler.Add(kategori);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori == null)
            return NotFound();

        return View(kategori);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, Kategori kategori)
    {
        if (id != kategori.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(kategori);

        _context.Kategoriler.Update(kategori);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Sil(int id)
    {
        var kategori = await _context.Kategoriler
            .Include(k => k.Kitaplar)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kategori == null)
            return NotFound();

        return View(kategori);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var kategori = await _context.Kategoriler
            .Include(k => k.Kitaplar)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kategori == null)
            return NotFound();

        if (kategori.Kitaplar != null && kategori.Kitaplar.Any())
        {
            ModelState.AddModelError("", "Bu kategoriye bağlı kitaplar var. Önce kitapları silin.");
            return View(kategori);
        }

        _context.Kategoriler.Remove(kategori);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
