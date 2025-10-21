using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public CustomersController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IEnumerable<Customer>> GetAll()
        => await _db.Customers
            .Include(c => c.ContactInfo)
            .Include(c => c.Address)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> Get(int id)
    {
        var c = await _db.Customers
            .Include(x => x.ContactInfo)
            .Include(x => x.Address)
            .FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : c;
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create(Customer c)
    {
        _db.Customers.Add(c);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer c)
    {
        if (id != c.Id) return BadRequest();
        _db.Entry(c).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        _db.Customers.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
