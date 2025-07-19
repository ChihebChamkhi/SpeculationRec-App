using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class RecSousTypesController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public RecSousTypesController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/recsoustypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecSousType>>> GetRecSousTypes()
        {
            return await _context.RecSousTypes.ToListAsync();
        }

        // GET: api/recsoustypes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<RecSousType>> GetRecSousType(Guid id)
        {
            var recSousType = await _context.RecSousTypes.FindAsync(id);
            return recSousType == null ? NotFound() : recSousType;
        }

        // POST: api/recsoustypes
        [HttpPost]
        public async Task<ActionResult<RecSousType>> PostRecSousType(RecSousType recSousType)
        {
            recSousType.Id = Guid.NewGuid();
            _context.RecSousTypes.Add(recSousType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRecSousType), new { id = recSousType.Id }, recSousType);
        }

        // PUT: api/recsoustypes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRecSousType(Guid id, RecSousType recSousType)
        {
            if (id != recSousType.Id) return BadRequest();

            _context.Entry(recSousType).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.RecSousTypes.Any(r => r.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/recsoustypes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecSousType(Guid id)
        {
            var recSousType = await _context.RecSousTypes.FindAsync(id);
            if (recSousType == null) return NotFound();

            _context.RecSousTypes.Remove(recSousType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
