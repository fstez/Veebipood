using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public InvoicesController(ApplicationDbContext db) => _db = db;

    // CRUD базовый
    [HttpGet]
    public async Task<IEnumerable<Invoice>> GetAll()
        => await _db.Invoices
            .Include(i => i.Customer)
            .Include(i => i.PaymentStatus)
            .Include(i => i.Lines).ThenInclude(l => l.Product)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Invoice>> Get(int id)
    {
        var inv = await _db.Invoices
            .Include(i => i.Customer)
            .Include(i => i.PaymentStatus)
            .Include(i => i.Lines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(i => i.Id == id);
        return inv is null ? NotFound() : inv;
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create(Invoice invoice)
    {
        // Автодата, если не передали
        if (invoice.Date == default) invoice.Date = DateTime.UtcNow;

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = invoice.Id }, invoice);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Invoice invoice)
    {
        if (id != invoice.Id) return BadRequest();
        var exists = await _db.Invoices.AnyAsync(i => i.Id == id);
        if (!exists) return NotFound();

        _db.Entry(invoice).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var inv = await _db.Invoices.FindAsync(id);
        if (inv is null) return NotFound();
        _db.Invoices.Remove(inv);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Требуемые выборки:

    // 1) Kõik maksmata arved kõikide klientide osas
    [HttpGet("unpaid")]
    public async Task<IEnumerable<Invoice>> GetAllUnpaid()
        => await _db.Invoices
            .Include(i => i.Customer)
            .Include(i => i.PaymentStatus)
            .Where(i => !i.PaymentStatus!.IsPaid)
            .ToListAsync();

    // 2) Kõik maksmata arved millel on maksetähtaeg ületatud
    [HttpGet("unpaid/overdue")]
    public async Task<IEnumerable<Invoice>> GetAllUnpaidOverdue()
        => await _db.Invoices
            .Include(i => i.Customer)
            .Include(i => i.PaymentStatus)
            .Where(i => !i.PaymentStatus!.IsPaid
                        && i.PaymentStatus!.DueDate.HasValue
                        && i.PaymentStatus!.DueDate.Value.Date < DateTime.UtcNow.Date)
            .ToListAsync();

    // 3) Kõik ühe kliendi maksmata arved
    [HttpGet("customer/{customerId:int}/unpaid")]
    public async Task<IEnumerable<Invoice>> GetCustomerUnpaid(int customerId)
        => await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Where(i => i.CustomerId == customerId && !i.PaymentStatus!.IsPaid)
            .ToListAsync();

    // 4) Kõik ühe kliendi maksmata arved millel on maksetähtaeg ületatud
    [HttpGet("customer/{customerId:int}/unpaid/overdue")]
    public async Task<IEnumerable<Invoice>> GetCustomerUnpaidOverdue(int customerId)
        => await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Where(i => i.CustomerId == customerId
                        && !i.PaymentStatus!.IsPaid
                        && i.PaymentStatus!.DueDate.HasValue
                        && i.PaymentStatus!.DueDate.Value.Date < DateTime.UtcNow.Date)
            .ToListAsync();

    // 5) Kõik ühe kliendi arved
    [HttpGet("customer/{customerId:int}")]
    public async Task<IEnumerable<Invoice>> GetCustomerInvoices(int customerId)
        => await _db.Invoices
            .Where(i => i.CustomerId == customerId)
            .Include(i => i.PaymentStatus)
            .ToListAsync();

    // 6) Ühe kliendi kõikide arvete summa kokku
    [HttpGet("customer/{customerId:int}/sum")]
    public async Task<decimal> GetCustomerInvoicesSum(int customerId)
        => await _db.Invoices
            .Where(i => i.CustomerId == customerId)
            .SumAsync(i => i.TotalAmount);
}
