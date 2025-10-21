using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ProductsController(ApplicationDbContext db) => _db = db;

    // CRUD
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        => await _db.Products.Include(p => p.Category).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> Get(int id)
    {
        var entity = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        return entity is null ? NotFound() : entity;
    }

    // Валидации: цена > 0, ExpirationDate не в прошлом при создании
    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product p)
    {
        if (p.Price <= 0) return BadRequest("Viga: hind peab olema suurem kui 0.");
        if (p.ExpirationDate.HasValue && p.ExpirationDate.Value.Date < DateTime.UtcNow.Date)
            return BadRequest("Viga: vananemisaeg ei tohi olla minevikus uue toote loomisel.");

        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    // При обновлении позволим менять дату на прошлую? Обычно — нельзя, оставим ту же проверку
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Product p)
    {
        if (id != p.Id) return BadRequest();
        if (p.Price <= 0) return BadRequest("Viga: hind peab olema suurem kui 0.");
        if (p.ExpirationDate.HasValue && p.ExpirationDate.Value.Date < DateTime.UtcNow.Date)
            return BadRequest("Viga: vananemisaeg ei tohi olla minevikus.");

        var exists = await _db.Products.AnyAsync(x => x.Id == id);
        if (!exists) return NotFound();

        _db.Entry(p).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        _db.Products.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Требуемые спец-эндпоинты:

    // 1) Aegunud tooted (expiration < today)
    [HttpGet("expired")]
    public async Task<IEnumerable<Product>> GetExpired()
        => await _db.Products.Where(p => p.ExpirationDate.HasValue &&
                                         p.ExpirationDate.Value.Date < DateTime.UtcNow.Date)
                             .ToListAsync();

    // 2) Kõikide toodete maksumus kokku (инвентаризационная стоимость = sum(price * stock))
    [HttpGet("sum-total")]
    public async Task<decimal> GetTotalInventoryValue()
        => await _db.Products.SumAsync(p => p.Price * p.Stock);

    // 3) Kõikide aegunud toodete maksumus kokku
    [HttpGet("expired/sum-total")]
    public async Task<decimal> GetExpiredInventoryValue()
        => await _db.Products
            .Where(p => p.ExpirationDate.HasValue && p.ExpirationDate.Value.Date < DateTime.UtcNow.Date)
            .SumAsync(p => p.Price * p.Stock);

    // 4) Mitteaktiivsed
    [HttpGet("inactive")]
    public async Task<IEnumerable<Product>> GetInactive()
        => await _db.Products.Where(p => !p.IsActive).ToListAsync();

    // 5) Aktiivsed
    [HttpGet("active")]
    public async Task<IEnumerable<Product>> GetActive()
        => await _db.Products.Where(p => p.IsActive).ToListAsync();
}
