using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TMessagingChatsController : ControllerBase
    {
        private readonly IMessagingChatRepository _repository;
        private readonly KaypicDbContext _context;

        public TMessagingChatsController(
            IMessagingChatRepository repository,
            KaypicDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        // GET: api/TMessagingChats
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        // GET: api/TMessagingChats/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var chat = await _repository.GetByIdAsync(id);
            return chat == null ? NotFound() : Ok(chat);
        }

        // POST: api/TMessagingChats
        [HttpPost]
        public async Task<IActionResult> Create(TMessagingChat chat)
        {
            // Vérifier que la TeamSeason existe
            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == chat.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {chat.TsId} does not exist.");

            // Vérifier que le Creator existe
            var creatorExists = await _context.MessagingPersonas
                                              .AnyAsync(mp => mp.MpId == chat.CreatedByMpId);
            if (!creatorExists)
                return BadRequest($"MessagingPersona (creator) with ID {chat.CreatedByMpId} does not exist.");

            // On laisse EF gérer CreatedAt si tu veux, ou tu gardes celui du body
            var created = await _repository.AddAsync(chat);
            return CreatedAtAction(nameof(GetById), new { id = created.McId }, created);
        }

        // PUT: api/TMessagingChats/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, TMessagingChat chat)
        {
            if (id != chat.McId)
                return BadRequest("Route id and body id must match.");

            // Vérifier que le chat existe vraiment
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // Vérifier que la TeamSeason existe
            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == chat.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {chat.TsId} does not exist.");

            // Vérifier que le Creator existe
            var creatorExists = await _context.MessagingPersonas
                                              .AnyAsync(mp => mp.MpId == chat.CreatedByMpId);
            if (!creatorExists)
                return BadRequest($"MessagingPersona (creator) with ID {chat.CreatedByMpId} does not exist.");

            // Mettre à jour seulement les champs scalaires
            existing.McStatus = chat.McStatus;
            existing.McTitle = chat.McTitle;
            existing.TsId = chat.TsId;
            existing.CreatedByMpId = chat.CreatedByMpId;
            existing.CreatedAt = chat.CreatedAt;

            var updated = await _repository.UpdateAsync(existing);
            return Ok(updated);
        }

        // DELETE: api/TMessagingChats/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
