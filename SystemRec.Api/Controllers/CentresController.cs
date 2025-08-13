using Microsoft.AspNetCore.Mvc;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class CentresController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CentresController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //  GET all active Centres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Centre>>> GetAll()
        {
            var list = await _unitOfWork.Repository<Centre>().GetAllAsync(c => c.IsActif);
            return Ok(list);
        }

        //  GET Centre by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Centre>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<Centre>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(entity);
        }

        //  POST create new Centre
        [HttpPost]
        public async Task<ActionResult<Centre>> Create([FromBody] Centre entity)
        {
            entity.Id = Guid.NewGuid();
            entity.IsActif = true;

            await _unitOfWork.Repository<Centre>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }

        //  PUT update Centre
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Centre entity)
        {
            if (id != entity.Id) return BadRequest("ID mismatch.");

            var existing = await _unitOfWork.Repository<Centre>().GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Label = entity.Label;
            existing.Code = entity.Code;
            existing.IsActif = entity.IsActif;

            _unitOfWork.Repository<Centre>().Update(existing);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE (soft delete) Centre
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<Centre>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<Centre>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
