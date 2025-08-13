using Microsoft.AspNetCore.Mvc;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class SousTypesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SousTypesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET all active SousTypes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SousType>>> GetAll()
        {
            var list = await _unitOfWork.Repository<SousType>().GetAllAsync(s => s.IsActif);
            return Ok(list);
        }

        //  GET SousType by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<SousType>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<SousType>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(entity);
        }

        //  POST create new SousType
        [HttpPost]
        public async Task<ActionResult<SousType>> Create([FromBody] SousType entity)
        {
            entity.Id = Guid.NewGuid();
            entity.IsActif = true;

            await _unitOfWork.Repository<SousType>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        //  PUT update SousType
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] SousType entity)
        {
            if (id != entity.Id) return BadRequest("ID mismatch.");

            var existing = await _unitOfWork.Repository<SousType>().GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Label = entity.Label;
            existing.IsActif = entity.IsActif;

            _unitOfWork.Repository<SousType>().Update(existing);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        //  DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<SousType>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<SousType>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
