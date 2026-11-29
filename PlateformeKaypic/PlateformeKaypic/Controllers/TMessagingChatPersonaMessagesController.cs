using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories;

namespace PlateformeKaypic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TMessagingChatPersonaMessagesController : ControllerBase
    {
        private readonly IMessagingChatPersonaMessageRepository _repository;
        private readonly KaypicDbContext _context;

        public TMessagingChatPersonaMessagesController(
            IMessagingChatPersonaMessageRepository repository,
            KaypicDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repository.GetAllAsync());

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var message = await _repository.GetByIdAsync(id);
            return message == null ? NotFound() : Ok(message);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TMessagingChatPersonaMessage message)
        {
            // 1) Vérifier que le ChatPersona existe (FK McrId -> McpId)
            var personaExists = await _context.MessagingChatPersonas
                                              .AnyAsync(cp => cp.McpId == message.McrId);
            if (!personaExists)
                return BadRequest($"ChatPersona with ID {message.McrId} does not exist.");

            // 2) Vérifier que la TeamSeason existe
            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == message.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {message.TsId} does not exist.");

            // 3) Si ReplyToId est renseigné, vérifier que le message existe
            if (message.ReplyToId.HasValue)
            {
                var parentExists = await _context.MessagingChatPersonaMessages
                                                 .AnyAsync(m => m.McpmId == message.ReplyToId.Value);
                if (!parentExists)
                    return BadRequest($"Parent message with ID {message.ReplyToId.Value} does not exist.");
            }

            var created = await _repository.AddAsync(message);
            return CreatedAtAction(nameof(GetById), new { id = created.McpmId }, created);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, TMessagingChatPersonaMessage message)
        {
            if (id != message.McpmId)
                return BadRequest("Route id and body id must match.");

            // Revalider les FK (comme pour POST)
            var personaExists = await _context.MessagingChatPersonas
                                              .AnyAsync(cp => cp.McpId == message.McrId);
            if (!personaExists)
                return BadRequest($"ChatPersona with ID {message.McrId} does not exist.");

            var seasonExists = await _context.TeamSeasons
                                             .AnyAsync(ts => ts.TsId == message.TsId);
            if (!seasonExists)
                return BadRequest($"TeamSeason with ID {message.TsId} does not exist.");

            if (message.ReplyToId.HasValue)
            {
                var parentExists = await _context.MessagingChatPersonaMessages
                                                 .AnyAsync(m => m.McpmId == message.ReplyToId.Value);
                if (!parentExists)
                    return BadRequest($"Parent message with ID {message.ReplyToId.Value} does not exist.");
            }

            var updated = await _repository.UpdateAsync(message);
            return Ok(updated);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? Ok() : NotFound();
        }
    }
}
