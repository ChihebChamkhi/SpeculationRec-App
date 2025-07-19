using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class MessageriesController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public MessageriesController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/messageries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Messagerie>>> GetMessageries()
        {
            return await _context.Messageries.ToListAsync();
        }

        // GET: api/messageries/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Messagerie>> GetMessagerie(Guid id)
        {
            var messagerie = await _context.Messageries.FindAsync(id);
            return messagerie == null ? NotFound() : messagerie;
        }

        // POST: api/messageries
        [HttpPost]
        public async Task<ActionResult<Messagerie>> PostMessagerie(Messagerie messagerie)
        {
            messagerie.Id = Guid.NewGuid(); // Auto-generate ID
            _context.Messageries.Add(messagerie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMessagerie), new { id = messagerie.Id }, messagerie);
        }

        // PUT: api/messageries/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMessagerie(Guid id, Messagerie messagerie)
        {
            if (id != messagerie.Id) return BadRequest();

            _context.Entry(messagerie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Messageries.Any(m => m.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/messageries/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMessagerie(Guid id)
        {
            var messagerie = await _context.Messageries.FindAsync(id);
            if (messagerie == null) return NotFound();

            _context.Messageries.Remove(messagerie);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
