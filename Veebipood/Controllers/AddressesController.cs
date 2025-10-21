using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AddressesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public AddressesController(ApplicationDbContext db) => _db = db;

    // GET /api/addresses
    [HttpGet]
    public async Task<IEnumerable<Address>> GetAll()
        => await _db.Addresses.ToListAsync();

    // GET /api/addresses/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Address>> Get(int id)
    {
        var address = await _db.Addresses.FindAsync(id);
        return address is null ? NotFound() : address;
    }

    // POST /api/addresses
    [HttpPost]
    public async Task<ActionResult<Address>> Create(Address address)
    {
        if (string.IsNullOrWhiteSpace(address.City))
            return BadRequest("Linna nimi on kohustuslik (City is required).");

        _db.Addresses.Add(address);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = address.Id }, address);
    }

    // PUT /api/addresses/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Address address)
    {
        if (id != address.Id)
            return BadRequest("ID ei ühti (IDs do not match).");

        _db.Entry(address).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/addresses/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var address = await _db.Addresses.FindAsync(id);
        if (address is null)
            return NotFound();

        _db.Addresses.Remove(address);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
