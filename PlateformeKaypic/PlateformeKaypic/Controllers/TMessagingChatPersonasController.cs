using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TMessagingChatPersonasController : ControllerBase
    {
        private readonly IMessagingChatPersonaRepository _repository;
        private readonly KaypicDbContext _context;

        public TMessagingChatPersonasController(
            IMessagingChatPersonaRepository repository,
            KaypicDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        // GET: api/TMessagingChatPersonas
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        // GET: api/TMessagingChatPersonas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cp = await _repository.GetByIdAsync(id);
            return cp == null ? NotFound() : Ok(cp);
        }

        // POST: api/TMessagingChatPersonas
        [HttpPost]
        public async Task<IActionResult> Create(TMessagingChatPersona chatPersona)
        {
            // 1) Valider le chat
            var chatExists = await _context.MessagingChats
                                           .AnyAsync(c => c.McId == chatPersona.McId);
            if (!chatExists)
                return BadRequest($"MessagingChat with ID {chatPersona.McId} does not exist.");

            // 2) Valider la persona
            var personaExists = await _context.MessagingPersonas
                                              .AnyAsync(p => p.MpId == chatPersona.MpId);
            if (!personaExists)
                return BadRequest($"MessagingPersona with ID {chatPersona.MpId} does not exist.");

            // 3) Valider la saison
            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == chatPersona.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {chatPersona.TsId} does not exist.");

            var created = await _repository.AddAsync(chatPersona);
            return CreatedAtAction(nameof(GetById), new { id = created.McpId }, created);
        }

        // PUT: api/TMessagingChatPersonas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TMessagingChatPersona chatPersona)
        {
            if (id != chatPersona.McpId)
                return BadRequest("Route id and body id must match.");

            // Re-valider les FK
            var chatExists = await _context.MessagingChats
                                           .AnyAsync(c => c.McId == chatPersona.McId);
            if (!chatExists)
                return BadRequest($"MessagingChat with ID {chatPersona.McId} does not exist.");

            var personaExists = await _context.MessagingPersonas
                                              .AnyAsync(p => p.MpId == chatPersona.MpId);
            if (!personaExists)
                return BadRequest($"MessagingPersona with ID {chatPersona.MpId} does not exist.");

            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == chatPersona.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {chatPersona.TsId} does not exist.");

            var updated = await _repository.UpdateAsync(chatPersona);
            return Ok(updated);
        }

        // DELETE: api/TMessagingChatPersonas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
