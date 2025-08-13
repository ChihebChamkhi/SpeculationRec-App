using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class RecSousTypesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RecSousTypesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET all active
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecSousTypeDto>>> GetAll()
        {
            var list = await _unitOfWork.Repository<RecSousType>()
                .GetAllAsync(r => r.IsActif);

            return Ok(_mapper.Map<IEnumerable<RecSousTypeDto>>(list));
        }

        // GET by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<RecSousTypeDto>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<RecSousType>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(_mapper.Map<RecSousTypeDto>(entity));
        }

        // GET by SousType
        [HttpGet("BySousType/{sousTypeId}")]
        public async Task<ActionResult<IEnumerable<RecSousTypeDto>>> GetBySousType(Guid sousTypeId)
        {
            var list = await _unitOfWork.Repository<RecSousType>()
                .GetAllAsync(r => r.FKSousType == sousTypeId && r.IsActif);

            return Ok(_mapper.Map<IEnumerable<RecSousTypeDto>>(list));
        }

        // GET by TypeReclamation
        [HttpGet("ByTypeReclamation/{typeReclamationId}")]
        public async Task<ActionResult<IEnumerable<RecSousTypeDto>>> GetByTypeReclamation(Guid typeReclamationId)
        {
            var list = await _unitOfWork.Repository<RecSousType>()
                .GetAllAsync(r => r.FKTypeReclamation == typeReclamationId && r.IsActif);

            return Ok(_mapper.Map<IEnumerable<RecSousTypeDto>>(list));
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<RecSousTypeDto>> Create([FromBody] RecSousTypeDto dto)
        {
            var entity = _mapper.Map<RecSousType>(dto);
            entity.Id = Guid.NewGuid();

            await _unitOfWork.Repository<RecSousType>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, _mapper.Map<RecSousTypeDto>(entity));
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RecSousTypeDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");

            var entity = await _unitOfWork.Repository<RecSousType>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            _unitOfWork.Repository<RecSousType>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE (soft)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<RecSousType>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<RecSousType>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
