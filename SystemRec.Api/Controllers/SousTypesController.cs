using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class SousTypesController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public SousTypesController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/soustypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SousType>>> GetSousTypes()
        {
            return await _context.SousTypes.ToListAsync();
        }

        // GET: api/soustypes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<SousType>> GetSousType(Guid id)
        {
            var sousType = await _context.SousTypes.FindAsync(id);
            return sousType == null ? NotFound() : sousType;
        }

        // POST: api/soustypes
        [HttpPost]
        public async Task<ActionResult<SousType>> PostSousType(SousType sousType)
        {
            sousType.Id = Guid.NewGuid();
            _context.SousTypes.Add(sousType);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSousType), new { id = sousType.Id }, sousType);
        }

        // PUT: api/soustypes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSousType(Guid id, SousType sousType)
        {
            if (id != sousType.Id) return BadRequest();

            _context.Entry(sousType).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SousTypes.Any(s => s.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/soustypes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSousType(Guid id)
        {
            var sousType = await _context.SousTypes.FindAsync(id);
            if (sousType == null) return NotFound();

            _context.SousTypes.Remove(sousType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
