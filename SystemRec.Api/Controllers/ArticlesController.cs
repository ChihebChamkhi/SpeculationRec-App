using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SystemRec.Api.DTOs;
using SystemRec.Core.Domain.Entities;
using SystemRec.Core.Interfaces;

namespace SystemRec.Api.Controllers
{
    [Route("SystemRec/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ArticlesController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //  GET all active Articles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetArticles()
        {
            var list = await _unitOfWork.Repository<Article>()
                .GetAllAsync(a => a.IsActif);

            return Ok(_mapper.Map<IEnumerable<ArticleDto>>(list));
        }

        //  GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ArticleDto>> GetArticle(Guid id)
        {
            var entity = await _unitOfWork.Repository<Article>().GetByIdAsync(id);
            if (entity == null || !entity.IsActif) return NotFound();

            return Ok(_mapper.Map<ArticleDto>(entity));
        }

        //  GET Articles by Speculation
        [HttpGet("BySpeculation/{speculationId}")]
        public async Task<ActionResult<IEnumerable<ArticleDto>>> GetBySpeculation(Guid speculationId)
        {
            var list = await _unitOfWork.Repository<Article>()
                .GetAllAsync(a => a.FKSpeculation == speculationId && a.IsActif);

            return Ok(_mapper.Map<IEnumerable<ArticleDto>>(list));
        }

        //  POST
        [HttpPost]
        public async Task<ActionResult<ArticleDto>> CreateArticle([FromBody] ArticleDto dto)
        {
            var entity = _mapper.Map<Article>(dto);
            entity.Id = Guid.NewGuid();

            await _unitOfWork.Repository<Article>().AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetArticle), new { id = entity.Id }, _mapper.Map<ArticleDto>(entity));
        }

        //  PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArticle(Guid id, [FromBody] ArticleDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");

            var entity = await _unitOfWork.Repository<Article>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            _mapper.Map(dto, entity);
            _unitOfWork.Repository<Article>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        //  DELETE 
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticle(Guid id)
        {
            var entity = await _unitOfWork.Repository<Article>().GetByIdAsync(id);
            if (entity == null) return NotFound();

            entity.IsActif = false; // Soft delete
            _unitOfWork.Repository<Article>().Update(entity);

            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
