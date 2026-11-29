using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TNewsController : ControllerBase
    {
        private readonly INewsRepository _repository;
        private readonly KaypicDbContext _context;

        public TNewsController(INewsRepository repository, KaypicDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var news = await _repository.GetByIdAsync(id);
            return news == null ? NotFound() : Ok(news);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TNews news)
        {
            // Vérifier que l'auteur existe
            var authorExists = await _context.MessagingPersonas
                                             .AnyAsync(mp => mp.MpId == news.NewsAuthorMpId);
            if (!authorExists)
                return BadRequest($"Author with ID {news.NewsAuthorMpId} does not exist.");

            // Vérifier que la TeamSeason existe
            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == news.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {news.TsId} does not exist.");

            var created = await _repository.AddAsync(news);
            return CreatedAtAction(nameof(GetById), new { id = created.NewsId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TNews news)
        {
            if (id != news.NewsId)
                return BadRequest("Route id and body id must match.");

            // Optionnel : revalider les FK si tu veux
            var authorExists = await _context.MessagingPersonas
                                             .AnyAsync(mp => mp.MpId == news.NewsAuthorMpId);
            if (!authorExists)
                return BadRequest($"Author with ID {news.NewsAuthorMpId} does not exist.");

            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == news.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {news.TsId} does not exist.");

            var updated = await _repository.UpdateAsync(news);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
