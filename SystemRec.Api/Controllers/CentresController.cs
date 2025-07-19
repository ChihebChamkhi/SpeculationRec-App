using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SystemRec.Core.Domain.Entities;
using SystemRec.Infrastructure.Persistence.Context;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class CentresController : ControllerBase
    {
        private readonly SystemRecDbContext _context;

        public CentresController(SystemRecDbContext context)
        {
            _context = context;
        }

        // GET: api/centres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Centre>>> GetCentres()
        {
            return await _context.Centres.ToListAsync();
        }

        // GET: api/centres/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Centre>> GetCentre(Guid id)
        {
            var centre = await _context.Centres.FindAsync(id);
            return centre == null ? NotFound() : centre;
        }

        // POST: api/centres
        [HttpPost]
        public async Task<ActionResult<Centre>> PostCentre(Centre centre)
        {
            centre.Id = Guid.NewGuid(); // Auto-generate ID
            _context.Centres.Add(centre);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCentre), new { id = centre.Id }, centre);
        }

        // PUT: api/centres/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCentre(Guid id, Centre centre)
        {
            if (id != centre.Id) return BadRequest();

            _context.Entry(centre).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Centres.Any(c => c.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/centres/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCentre(Guid id)
        {
            var centre = await _context.Centres.FindAsync(id);
            if (centre == null) return NotFound();

            _context.Centres.Remove(centre);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
