using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class CentreSpeculationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CentreSpeculationsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //  GET all active CentreSpeculations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CentreSpeculationDto>>> GetAll()
        {
            var list = await _unitOfWork.Repository<CentreSpeculation>()
                .GetAllAsync(cs => cs.IsActif);

            return Ok(_mapper.Map<IEnumerable<CentreSpeculationDto>>(list));
        }

        //  GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<CentreSpeculationDto>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<CentreSpeculation>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(_mapper.Map<CentreSpeculationDto>(entity));
        }

        //  GET CentreSpeculations by Centre
        [HttpGet("ByCentre/{centreId}")]
        public async Task<ActionResult<IEnumerable<CentreSpeculationDto>>> GetByCentre(Guid centreId)
        {
            var list = await _unitOfWork.Repository<CentreSpeculation>()
                .GetAllAsync(cs => cs.FKCentre == centreId && cs.IsActif);

            return Ok(_mapper.Map<IEnumerable<CentreSpeculationDto>>(list));
        }

        //  GET CentreSpeculations by Speculation
        [HttpGet("BySpeculation/{speculationId}")]
        public async Task<ActionResult<IEnumerable<CentreSpeculationDto>>> GetBySpeculation(Guid speculationId)
        {
            var list = await _unitOfWork.Repository<CentreSpeculation>()
                .GetAllAsync(cs => cs.FKSpeculation == speculationId && cs.IsActif);

            return Ok(_mapper.Map<IEnumerable<CentreSpeculationDto>>(list));
        }

        //  POST
        [HttpPost]
        public async Task<ActionResult<CentreSpeculationDto>> Create([FromBody] CentreSpeculationDto dto)
        {
            var entity = _mapper.Map<CentreSpeculation>(dto);
            entity.Id = Guid.NewGuid();

            await _unitOfWork.Repository<CentreSpeculation>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, _mapper.Map<CentreSpeculationDto>(entity));
        }

        //  PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CentreSpeculationDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");

            var entity = await _unitOfWork.Repository<CentreSpeculation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            _unitOfWork.Repository<CentreSpeculation>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        //  DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<CentreSpeculation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<CentreSpeculation>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
