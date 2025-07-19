using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class TypeReclamationsController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public TypeReclamationsController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/typereclamations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TypeReclamation>>> GetTypeReclamations()
        {
            return await _context.TypeReclamations.ToListAsync();
        }

        // GET: api/typereclamations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TypeReclamation>> GetTypeReclamation(Guid id)
        {
            var typeReclamation = await _context.TypeReclamations.FindAsync(id);
            return typeReclamation == null ? NotFound() : typeReclamation;
        }

        // POST: api/typereclamations
        [HttpPost]
        public async Task<ActionResult<TypeReclamation>> PostTypeReclamation(TypeReclamation typeReclamation)
        {
            typeReclamation.Id = Guid.NewGuid();
            _context.TypeReclamations.Add(typeReclamation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTypeReclamation), new { id = typeReclamation.Id }, typeReclamation);
        }

        // PUT: api/typereclamations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTypeReclamation(Guid id, TypeReclamation typeReclamation)
        {
            if (id != typeReclamation.Id) return BadRequest();

            _context.Entry(typeReclamation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.TypeReclamations.Any(t => t.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/typereclamations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTypeReclamation(Guid id)
        {
            var typeReclamation = await _context.TypeReclamations.FindAsync(id);
            if (typeReclamation == null) return NotFound();

            _context.TypeReclamations.Remove(typeReclamation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
