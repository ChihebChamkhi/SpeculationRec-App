using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class SpeculationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SpeculationsController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //  GET all active Speculations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpeculationDto>>> GetSpeculations()
        {
            var list = await _unitOfWork.Repository<Speculation>()
                .GetAllAsync(s => s.IsActif);

            return Ok(_mapper.Map<IEnumerable<SpeculationDto>>(list));
        }

        //  GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<SpeculationDto>> GetSpeculation(Guid id)
        {
            var entity = await _unitOfWork.Repository<Speculation>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(_mapper.Map<SpeculationDto>(entity));
        }

        // GET Speculations by Utilisateur
        [HttpGet("ByUtilisateur/{utilisateurId}")]
        public async Task<ActionResult<IEnumerable<SpeculationDto>>> GetByUtilisateur(Guid utilisateurId)
        {
            var list = await _unitOfWork.Repository<Speculation>()
                .GetAllAsync(s => s.FKUtilisateur == utilisateurId && s.IsActif);

            return Ok(_mapper.Map<IEnumerable<SpeculationDto>>(list));
        }

        //  POST
        [HttpPost]
        public async Task<ActionResult<SpeculationDto>> CreateSpeculation([FromBody] SpeculationDto dto)
        {
            var entity = _mapper.Map<Speculation>(dto);
            entity.Id = Guid.NewGuid();

            await _unitOfWork.Repository<Speculation>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetSpeculation), new { id = entity.Id }, _mapper.Map<SpeculationDto>(entity));
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSpeculation(Guid id, [FromBody] SpeculationDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");

            var entity = await _unitOfWork.Repository<Speculation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            _unitOfWork.Repository<Speculation>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        //  DELETE 
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpeculation(Guid id)
        {
            var entity = await _unitOfWork.Repository<Speculation>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<Speculation>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }


        // Get Speculations by Centre
        [HttpGet("ByCentre/{centreId}")]
        public async Task<ActionResult<IEnumerable<SpeculationDto>>> GetSpeculationsByCentre(Guid centreId)
        {
            
            var centreExists = (await _unitOfWork.Repository<Centre>()
                .GetAllAsync(c => c.Id == centreId && c.IsActif))
                .Any();

            if (!centreExists)
                return NotFound($"No active Centre with ID {centreId}");

            
            var centreSpeculations = await _unitOfWork.Repository<CentreSpeculation>()
                .GetAllAsync(cs => cs.FKCentre == centreId && cs.IsActif);

            
            var speculationIds = centreSpeculations.Select(cs => cs.FKSpeculation).Distinct();

            
            var speculations = await _unitOfWork.Repository<Speculation>()
                .GetAllAsync(s => speculationIds.Contains(s.Id) && s.IsActif);

            return Ok(_mapper.Map<IEnumerable<SpeculationDto>>(speculations));
        }




    }
}
