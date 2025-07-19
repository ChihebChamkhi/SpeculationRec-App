using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class UsinesController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public UsinesController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/usines
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usine>>> GetUsines()
        {
            return await _context.Usines.ToListAsync();
        }

        // GET: api/usines/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Usine>> GetUsine(Guid id)
        {
            var usine = await _context.Usines.FindAsync(id);
            return usine == null ? NotFound() : usine;
        }

        // POST: api/usines
        [HttpPost]
        public async Task<ActionResult<Usine>> PostUsine(Usine usine)
        {
            usine.Id = Guid.NewGuid(); // Auto-generate ID
            _context.Usines.Add(usine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsine), new { id = usine.Id }, usine);
        }

        // PUT: api/usines/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsine(Guid id, Usine usine)
        {
            if (id != usine.Id) return BadRequest();

            _context.Entry(usine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Usines.Any(u => u.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/usines/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsine(Guid id)
        {
            var usine = await _context.Usines.FindAsync(id);
            if (usine == null) return NotFound();

            _context.Usines.Remove(usine);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
