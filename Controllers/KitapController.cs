using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using kutuphane.Data;
using kutuphane.Models;

namespace kutuphane.Controllers;

public class KitapController : Controller
{
    private readonly AppDbContext _context;

    public KitapController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var kitaplar = await _context.Kitaplar
            .Include(k => k.Kategori)
            .ToListAsync();
        return View(kitaplar);
    }

    public async Task<IActionResult> Olustur()
    {
        await KategorileriYukleAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(Kitap kitap)
    {
        if (!ModelState.IsValid)
        {
            await KategorileriYukleAsync();
            return View(kitap);
        }

        _context.Kitaplar.Add(kitap);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var kitap = await _context.Kitaplar.FindAsync(id);
        if (kitap == null)
            return NotFound();

        await KategorileriYukleAsync(kitap.KategoriId);
        return View(kitap);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, Kitap kitap)
    {
        if (id != kitap.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await KategorileriYukleAsync(kitap.KategoriId);
            return View(kitap);
        }

        _context.Kitaplar.Update(kitap);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Sil(int id)
    {
        var kitap = await _context.Kitaplar
            .Include(k => k.Kategori)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kitap == null)
            return NotFound();

        return View(kitap);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla(int id)
    {
        var kitap = await _context.Kitaplar.FindAsync(id);
        if (kitap == null)
            return NotFound();

        _context.Kitaplar.Remove(kitap);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task KategorileriYukleAsync(int? secilenId = null)
    {
        var kategoriler = await _context.Kategoriler.ToListAsync();
        ViewBag.KategoriId = new SelectList(kategoriler, "Id", "Ad", secilenId);
    }
}
