using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Repositories
{
    public class MessagingChatPersonaRepository : IMessagingChatPersonaRepository
    {
        private readonly KaypicDbContext _context;

        public MessagingChatPersonaRepository(KaypicDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TMessagingChatPersona>> GetAllAsync() =>
            await _context.MessagingChatPersonas
                .Include(cp => cp.Chat)
                .Include(cp => cp.TeamSeason)
                .Include(cp => cp.Persona)
                .ToListAsync();

        public async Task<TMessagingChatPersona?> GetByIdAsync(int id) =>
            await _context.MessagingChatPersonas
                .Include(cp => cp.Chat)
                .Include(cp => cp.TeamSeason)
                .Include(cp => cp.Persona)
                .FirstOrDefaultAsync(cp => cp.McpId == id);

        public async Task<TMessagingChatPersona> AddAsync(TMessagingChatPersona entity)
        {
            _context.MessagingChatPersonas.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TMessagingChatPersona> UpdateAsync(TMessagingChatPersona entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MessagingChatPersonas.FindAsync(id);
            if (entity == null) return false;

            _context.MessagingChatPersonas.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
