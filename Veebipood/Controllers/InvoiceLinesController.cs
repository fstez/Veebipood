using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceLinesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public InvoiceLinesController(ApplicationDbContext db) => _db = db;

    // GET /api/invoicelines
    [HttpGet]
    public async Task<IEnumerable<InvoiceLine>> GetAll()
        => await _db.InvoiceLines
            .Include(l => l.Product)
            .Include(l => l.Invoice)
            .ToListAsync();

    // GET /api/invoicelines/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvoiceLine>> Get(int id)
    {
        var line = await _db.InvoiceLines
            .Include(l => l.Product)
            .Include(l => l.Invoice)
            .FirstOrDefaultAsync(l => l.Id == id);

        return line is null ? NotFound() : line;
    }

    // POST /api/invoicelines
    [HttpPost]
    public async Task<ActionResult<InvoiceLine>> Create(InvoiceLine line)
    {
        // Проверки на корректность данных
        if (line.Quantity <= 0)
            return BadRequest("Kogus peab olema suurem kui 0 (Quantity must be > 0).");

        var product = await _db.Products.FindAsync(line.ProductId);
        if (product is null)
            return BadRequest("Toode ei leitud (Product not found).");

        // Автоматически проставляем цену и сумму
        line.UnitPrice = product.Price;
        line.LineTotal = product.Price * line.Quantity;

        _db.InvoiceLines.Add(line);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = line.Id }, line);
    }

    // PUT /api/invoicelines/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, InvoiceLine line)
    {
        if (id != line.Id)
            return BadRequest("ID ei ühti (IDs do not match).");

        var product = await _db.Products.FindAsync(line.ProductId);
        if (product is null)
            return BadRequest("Toode ei leitud (Product not found).");

        // Пересчёт суммы при обновлении
        line.UnitPrice = product.Price;
        line.LineTotal = product.Price * line.Quantity;

        _db.Entry(line).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/invoicelines/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var line = await _db.InvoiceLines.FindAsync(id);
        if (line is null)
            return NotFound();

        _db.InvoiceLines.Remove(line);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
