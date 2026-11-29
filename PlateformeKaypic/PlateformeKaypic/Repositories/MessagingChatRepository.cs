using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Repositories
{
    public class MessagingChatRepository : IMessagingChatRepository
    {
        private readonly KaypicDbContext _context;
        public MessagingChatRepository(KaypicDbContext context) => _context = context;

        public async Task<IEnumerable<TMessagingChat>> GetAllAsync() =>
            await _context.MessagingChats
                .Include(c => c.TeamSeason)
                .Include(c => c.Creator)
                .ToListAsync();

        public async Task<TMessagingChat?> GetByIdAsync(int id) =>
            await _context.MessagingChats
                .Include(c => c.TeamSeason)
                .Include(c => c.Creator)
                .FirstOrDefaultAsync(c => c.McId == id);

        public async Task<TMessagingChat> AddAsync(TMessagingChat entity)
        {
            _context.MessagingChats.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TMessagingChat> UpdateAsync(TMessagingChat entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MessagingChats.FindAsync(id);
            if (entity == null) return false;

            _context.MessagingChats.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
