using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class FicheReclamationsController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public FicheReclamationsController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/ficheReclamations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FicheReclamation>>> GetFicheReclamations()
        {
            return await _context.FicheReclamations.ToListAsync();
        }

        // GET: api/ficheReclamations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<FicheReclamation>> GetFicheReclamation(Guid id)
        {
            var fiche = await _context.FicheReclamations.FindAsync(id);
            return fiche == null ? NotFound() : fiche;
        }

        // POST: api/ficheReclamations
        [HttpPost]
        public async Task<ActionResult<FicheReclamation>> PostFicheReclamation(FicheReclamation ficheReclamation)
        {
            ficheReclamation.Id = Guid.NewGuid();
            _context.FicheReclamations.Add(ficheReclamation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFicheReclamation), new { id = ficheReclamation.Id }, ficheReclamation);
        }

        // PUT: api/ficheReclamations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFicheReclamation(Guid id, FicheReclamation ficheReclamation)
        {
            if (id != ficheReclamation.Id) return BadRequest();

            _context.Entry(ficheReclamation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.FicheReclamations.Any(f => f.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/ficheReclamations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFicheReclamation(Guid id)
        {
            var fiche = await _context.FicheReclamations.FindAsync(id);
            if (fiche == null) return NotFound();

            _context.FicheReclamations.Remove(fiche);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
