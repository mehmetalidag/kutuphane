using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kutuphane.Data;
using kutuphane.Dtos;
using kutuphane.Models;

namespace kutuphane.Controllers;

[ApiController]
[Route("api/kategori")]
public class KategoriApiController : ControllerBase
{
    private readonly AppDbContext _context;

    public KategoriApiController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var liste = await _context.Kategoriler
            .Select(k => new KategoriDto(k.Id, k.Ad, k.Aciklama))
            .ToListAsync();

        return Ok(liste);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var kategori = await _context.Kategoriler
            .Where(k => k.Id == id)
            .Select(k => new KategoriDto(k.Id, k.Ad, k.Aciklama))
            .FirstOrDefaultAsync();

        if (kategori == null)
            return NotFound();

        return Ok(kategori);
    }

    [HttpPost]
    public async Task<IActionResult> Olustur(KategoriIstek istek)
    {
        var kategori = new Kategori { Ad = istek.Ad, Aciklama = istek.Aciklama };

        _context.Kategoriler.Add(kategori);
        await _context.SaveChangesAsync();

        var dto = new KategoriDto(kategori.Id, kategori.Ad, kategori.Aciklama);
        return CreatedAtAction(nameof(GetById), new { id = kategori.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Guncelle(int id, KategoriIstek istek)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori == null)
            return NotFound();

        kategori.Ad = istek.Ad;
        kategori.Aciklama = istek.Aciklama;

        await _context.SaveChangesAsync();

        return Ok(new KategoriDto(kategori.Id, kategori.Ad, kategori.Aciklama));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Sil(int id)
    {
        var kategori = await _context.Kategoriler
            .Include(k => k.Kitaplar)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kategori == null)
            return NotFound();

        if (kategori.Kitaplar != null && kategori.Kitaplar.Any())
            return Conflict("Bu kategoriye bağlı kitaplar var. Önce kitapları silin.");

        _context.Kategoriler.Remove(kategori);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
