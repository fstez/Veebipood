using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentStatusesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public PaymentStatusesController(ApplicationDbContext db) => _db = db;

    // GET /api/paymentstatuses
    [HttpGet]
    public async Task<IEnumerable<PaymentStatus>> GetAll()
        => await _db.PaymentStatuses.ToListAsync();

    // GET /api/paymentstatuses/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentStatus>> Get(int id)
    {
        var status = await _db.PaymentStatuses.FindAsync(id);
        return status is null ? NotFound() : status;
    }

    //  POST /api/paymentstatuses
    [HttpPost]
    public async Task<ActionResult<PaymentStatus>> Create(PaymentStatus status)
    {
        // Валидации
        if (status.DueDate.HasValue && status.DueDate.Value.Date < DateTime.UtcNow.Date)
            return BadRequest("Maksetähtaeg ei tohi olla minevikus (Due date cannot be in the past).");

        if (status.IsPaid && (status.PaidAmount is null || status.PaidAmount <= 0))
            return BadRequest("Makstud summa peab olema suurem kui 0 (Paid amount must be > 0).");

        _db.PaymentStatuses.Add(status);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = status.Id }, status);
    }

    // PUT /api/paymentstatuses/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PaymentStatus status)
    {
        if (id != status.Id)
            return BadRequest("ID ei ühti (IDs do not match).");

        _db.Entry(status).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/paymentstatuses/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var status = await _db.PaymentStatuses.FindAsync(id);
        if (status is null)
            return NotFound();

        _db.PaymentStatuses.Remove(status);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
