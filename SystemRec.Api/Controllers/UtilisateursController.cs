using Microsoft.AspNetCore.Mvc;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class UtilisateurController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public UtilisateurController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: All Utilisateurs (active + inactive)
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _unitOfWork.Repository<Utilisateur>().GetAllAsync();
            return Ok(users);
        }

        // GET: Active Utilisateurs only
        [HttpGet]
        public async Task<IActionResult> GetActiveUsers()
        {
            var users = await _unitOfWork.Repository<Utilisateur>().GetAllAsync(u => u.IsActif);
            return Ok(users);
        }








        //  GET: Utilisateur by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _unitOfWork.Repository<Utilisateur>().GetByIdAsync(id);
            if (user == null || !user.IsActif)
                return NotFound($"Utilisateur with ID {id} not found or inactive.");

            return Ok(user);
        }

        //  POST: Create a new Utilisateur
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Utilisateur user)
        {
            user.Id = Guid.NewGuid();
            user.IsActif = true;

            await _unitOfWork.Repository<Utilisateur>().AddAsync(user);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        //  PUT: Update Utilisateur
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Utilisateur updatedUser)
        {
            if (id != updatedUser.Id)
                return BadRequest("ID mismatch.");

            var existing = await _unitOfWork.Repository<Utilisateur>().GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Utilisateur with ID {id} not found.");

        
            existing.NomPrenom = updatedUser.NomPrenom;
            existing.Matricule = updatedUser.Matricule;
            existing.Password = updatedUser.Password;
            existing.Role = updatedUser.Role;
            existing.AdresseMessagerie = updatedUser.AdresseMessagerie;
            existing.IsActif = updatedUser.IsActif;

            _unitOfWork.Repository<Utilisateur>().Update(existing);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE 
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _unitOfWork.Repository<Utilisateur>().GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Utilisateur with ID {id} not found.");

            existing.IsActif = false; 
            _unitOfWork.Repository<Utilisateur>().Update(existing);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
