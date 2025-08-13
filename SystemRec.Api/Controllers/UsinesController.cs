using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class UsineController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UsineController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //  GET: All Usines (active only)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usines = await _unitOfWork.Repository<Usine>().GetAllAsync(u => u.IsActif);
            var dtoList = _mapper.Map<IEnumerable<UsineDto>>(usines);
            return Ok(dtoList);
        }

        // GET: Usine by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var usine = await _unitOfWork.Repository<Usine>().GetByIdAsync(id);
            if (usine == null || !usine.IsActif)
                return NotFound($"Usine with ID {id} not found or inactive.");

            return Ok(_mapper.Map<UsineDto>(usine));
        }

        //  GET: Usines by Utilisateur
        [HttpGet("ByUtilisateur/{utilisateurId}")]
        public async Task<IActionResult> GetByUtilisateur(Guid utilisateurId)
        {
            var usines = await _unitOfWork.Repository<Usine>().GetAllAsync(u => u.FKUtilisateur == utilisateurId && u.IsActif);
            var dtoList = _mapper.Map<IEnumerable<UsineDto>>(usines);

            return Ok(dtoList);
        }

        //  POST: Create new Usine
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UsineDto dto)
        {
            var usine = _mapper.Map<Usine>(dto);
            usine.Id = Guid.NewGuid();
            usine.IsActif = true;

            await _unitOfWork.Repository<Usine>().AddAsync(usine);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = usine.Id }, _mapper.Map<UsineDto>(usine));
        }

        //  PUT: Update Usine
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UsineDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch.");

            var existing = await _unitOfWork.Repository<Usine>().GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Usine with ID {id} not found.");

            //  Update fields
            existing.NomUsine = dto.NomUsine;
            existing.FKUtilisateur = dto.FKUtilisateur;
            existing.IsActif = dto.IsActif;

            _unitOfWork.Repository<Usine>().Update(existing);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        //  DELETE 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var usine = await _unitOfWork.Repository<Usine>().GetByIdAsync(id);
            if (usine == null)
                return NotFound($"Usine with ID {id} not found.");

            usine.IsActif = false;
            _unitOfWork.Repository<Usine>().Update(usine);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
