using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories
{
    public class MessagingChatPersonaMessageRepository : IMessagingChatPersonaMessageRepository
    {
        private readonly KaypicDbContext _context;
        public MessagingChatPersonaMessageRepository(KaypicDbContext context) => _context = context;

        public async Task<IEnumerable<TMessagingChatPersonaMessage>> GetAllAsync() =>
            await _context.MessagingChatPersonaMessages
                .Include(m => m.ChatPersona)
                .Include(m => m.TeamSeason)
                .ToListAsync();

        public async Task<TMessagingChatPersonaMessage?> GetByIdAsync(long id) =>
            await _context.MessagingChatPersonaMessages
                .Include(m => m.ChatPersona)
                .Include(m => m.TeamSeason)
                .FirstOrDefaultAsync(m => m.McpmId == id);

        public async Task<TMessagingChatPersonaMessage> AddAsync(TMessagingChatPersonaMessage entity)
        {
            _context.MessagingChatPersonaMessages.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TMessagingChatPersonaMessage> UpdateAsync(TMessagingChatPersonaMessage entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _context.MessagingChatPersonaMessages.FindAsync(id);
            if (entity == null) return false;
            _context.MessagingChatPersonaMessages.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
