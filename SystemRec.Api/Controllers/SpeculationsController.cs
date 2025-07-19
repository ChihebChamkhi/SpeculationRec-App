using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class SpeculationsController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public SpeculationsController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/speculations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Speculation>>> GetSpeculations()
        {
            return await _context.Speculations.ToListAsync();
        }

        // GET: api/speculations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Speculation>> GetSpeculation(Guid id)
        {
            var speculation = await _context.Speculations.FindAsync(id);
            return speculation == null ? NotFound() : speculation;
        }

        // POST: api/speculations
        [HttpPost]
        public async Task<ActionResult<Speculation>> PostSpeculation(Speculation speculation)
        {
            speculation.Id = Guid.NewGuid(); // Auto-generate ID
            _context.Speculations.Add(speculation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSpeculation), new { id = speculation.Id }, speculation);
        }

        // PUT: api/speculations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSpeculation(Guid id, Speculation speculation)
        {
            if (id != speculation.Id) return BadRequest();

            _context.Entry(speculation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Speculations.Any(s => s.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/speculations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpeculation(Guid id)
        {
            var speculation = await _context.Speculations.FindAsync(id);
            if (speculation == null) return NotFound();

            _context.Speculations.Remove(speculation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
