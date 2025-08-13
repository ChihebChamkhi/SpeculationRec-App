using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class FicheReclamationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FicheReclamationsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // GET all active FicheReclamations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FicheReclamationDto>>> GetAll()
        {
            var list = await _unitOfWork.Repository<FicheReclamation>()
                .GetAllAsync(f => f.IsActif);

            return Ok(_mapper.Map<IEnumerable<FicheReclamationDto>>(list));
        }

        // GET by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<FicheReclamationDto>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<FicheReclamation>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(_mapper.Map<FicheReclamationDto>(entity));
        }

        // GET by CentreSpeculation
        [HttpGet("ByCentreSpeculation/{centreSpeculationId}")]
        public async Task<ActionResult<IEnumerable<FicheReclamationDto>>> GetByCentreSpeculation(Guid centreSpeculationId)
        {
            var list = await _unitOfWork.Repository<FicheReclamation>()
                .GetAllAsync(f => f.FKCentreSpeculation == centreSpeculationId && f.IsActif);

            return Ok(_mapper.Map<IEnumerable<FicheReclamationDto>>(list));
        }

        // GET by RecSousType
        [HttpGet("ByRecSousType/{recSousTypeId}")]
        public async Task<ActionResult<IEnumerable<FicheReclamationDto>>> GetByRecSousType(Guid recSousTypeId)
        {
            var list = await _unitOfWork.Repository<FicheReclamation>()
                .GetAllAsync(f => f.FKRec_soustype == recSousTypeId && f.IsActif);

            return Ok(_mapper.Map<IEnumerable<FicheReclamationDto>>(list));
        }

        // GET by Usine
        [HttpGet("ByUsine/{usineId}")]
        public async Task<ActionResult<IEnumerable<FicheReclamationDto>>> GetByUsine(Guid usineId)
        {
            var list = await _unitOfWork.Repository<FicheReclamation>()
                .GetAllAsync(f => f.FKUsine == usineId && f.IsActif);

            return Ok(_mapper.Map<IEnumerable<FicheReclamationDto>>(list));
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<FicheReclamationDto>> Create([FromBody] FicheReclamationDto dto)
        {
            var entity = _mapper.Map<FicheReclamation>(dto);
            entity.Id = Guid.NewGuid();

            await _unitOfWork.Repository<FicheReclamation>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, _mapper.Map<FicheReclamationDto>(entity));
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] FicheReclamationDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");

            var entity = await _unitOfWork.Repository<FicheReclamation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            _unitOfWork.Repository<FicheReclamation>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE (soft)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<FicheReclamation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<FicheReclamation>().Update(entity);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
