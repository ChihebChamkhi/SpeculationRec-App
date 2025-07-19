using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class CentreSpeculationsController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public CentreSpeculationsController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/centrespeculations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CentreSpeculation>>> GetCentreSpeculations()
        {
            return await _context.CentreSpeculations.ToListAsync();
        }

        // GET: api/centrespeculations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CentreSpeculation>> GetCentreSpeculation(Guid id)
        {
            var centreSpeculation = await _context.CentreSpeculations.FindAsync(id);
            return centreSpeculation == null ? NotFound() : centreSpeculation;
        }

        // POST: api/centrespeculations
        [HttpPost]
        public async Task<ActionResult<CentreSpeculation>> PostCentreSpeculation(CentreSpeculation centreSpeculation)
        {
            centreSpeculation.Id = Guid.NewGuid(); // Auto-generate ID
            _context.CentreSpeculations.Add(centreSpeculation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCentreSpeculation), new { id = centreSpeculation.Id }, centreSpeculation);
        }

        // PUT: api/centrespeculations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCentreSpeculation(Guid id, CentreSpeculation centreSpeculation)
        {
            if (id != centreSpeculation.Id) return BadRequest();

            _context.Entry(centreSpeculation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.CentreSpeculations.Any(cs => cs.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/centrespeculations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCentreSpeculation(Guid id)
        {
            var centreSpeculation = await _context.CentreSpeculations.FindAsync(id);
            if (centreSpeculation == null) return NotFound();

            _context.CentreSpeculations.Remove(centreSpeculation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
