using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Veebipood.Data;
using Veebipood.Models;

namespace Veebipood.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactInfoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ContactInfoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/contactinfo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactInfo>>> GetAll()
        {
            return await _context.Set<ContactInfo>().ToListAsync();
        }

        // GET: api/contactinfo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ContactInfo>> GetById(int id)
        {
            var contact = await _context.Set<ContactInfo>().FindAsync(id);

            if (contact == null)
                return NotFound(new { message = $"ContactInfo with ID {id} not found." });

            return contact;
        }

        // POST: api/contactinfo
        [HttpPost]
        public async Task<ActionResult<ContactInfo>> Create(ContactInfo contact)
        {
            if (string.IsNullOrWhiteSpace(contact.Email) && string.IsNullOrWhiteSpace(contact.Phone))
                return BadRequest(new { message = "At least one of Email or Phone must be provided." });

            _context.Set<ContactInfo>().Add(contact);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
        }

        // PUT: api/contactinfo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ContactInfo updated)
        {
            var existing = await _context.Set<ContactInfo>().FindAsync(id);
            if (existing == null)
                return NotFound(new { message = $"ContactInfo with ID {id} not found." });

            existing.Phone = updated.Phone;
            existing.Email = updated.Email;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        // DELETE: api/contactinfo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.Set<ContactInfo>().FindAsync(id);
            if (contact == null)
                return NotFound(new { message = $"ContactInfo with ID {id} not found." });

            _context.Set<ContactInfo>().Remove(contact);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"ContactInfo with ID {id} deleted." });
        }
    }
}
