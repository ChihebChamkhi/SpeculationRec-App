using Microsoft.AspNetCore.Mvc;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class TypeReclamationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public TypeReclamationsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET all active
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TypeReclamation>>> GetAll()
        {
            var list = await _unitOfWork.Repository<TypeReclamation>()
                .GetAllAsync(t => t.IsActif);
            return Ok(list);
        }

        // GET by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<TypeReclamation>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<TypeReclamation>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(entity);
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<TypeReclamation>> Create([FromBody] TypeReclamation entity)
        {
            entity.Id = Guid.NewGuid();
            entity.IsActif = true;

            await _unitOfWork.Repository<TypeReclamation>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TypeReclamation entity)
        {
            if (id != entity.Id) return BadRequest("ID mismatch.");

            var existing = await _unitOfWork.Repository<TypeReclamation>().GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Label = entity.Label;
            existing.IsActif = entity.IsActif;

            _unitOfWork.Repository<TypeReclamation>().Update(existing);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<TypeReclamation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<TypeReclamation>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
