using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class MessageriesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MessageriesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //  GET all active Messageries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MessagerieDto>>> GetAll()
        {
            var list = await _unitOfWork.Repository<Messagerie>()
                .GetAllAsync(m => m.IsActif);

            return Ok(_mapper.Map<IEnumerable<MessagerieDto>>(list));
        }

        //  GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<MessagerieDto>> Get(Guid id)
        {
            var entity = await _unitOfWork.Repository<Messagerie>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(_mapper.Map<MessagerieDto>(entity));
        }

        //  GET Messageries by Utilisateur
        [HttpGet("ByUtilisateur/{utilisateurId}")]
        public async Task<ActionResult<IEnumerable<MessagerieDto>>> GetByUtilisateur(Guid utilisateurId)
        {
            var list = await _unitOfWork.Repository<Messagerie>()
                .GetAllAsync(m => m.FKUtilisateur == utilisateurId && m.IsActif);

            return Ok(_mapper.Map<IEnumerable<MessagerieDto>>(list));
        }

        //  GET Messageries by Speculation
        [HttpGet("BySpeculation/{speculationId}")]
        public async Task<ActionResult<IEnumerable<MessagerieDto>>> GetBySpeculation(Guid speculationId)
        {
            var list = await _unitOfWork.Repository<Messagerie>()
                .GetAllAsync(m => m.FKSpeculation == speculationId && m.IsActif);

            return Ok(_mapper.Map<IEnumerable<MessagerieDto>>(list));
        }

        //  POST
        [HttpPost]
        public async Task<ActionResult<MessagerieDto>> Create([FromBody] MessagerieDto dto)
        {
            var entity = _mapper.Map<Messagerie>(dto);
            entity.Id = Guid.NewGuid();

            await _unitOfWork.Repository<Messagerie>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, _mapper.Map<MessagerieDto>(entity));
        }

        //  PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MessagerieDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");

            var entity = await _unitOfWork.Repository<Messagerie>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            _unitOfWork.Repository<Messagerie>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        //  DELETE 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _unitOfWork.Repository<Messagerie>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false;
            _unitOfWork.Repository<Messagerie>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
