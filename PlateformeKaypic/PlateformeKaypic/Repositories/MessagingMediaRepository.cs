using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories
{
    public class MessagingMediaRepository : IMessagingMediaRepository
    {
        private readonly KaypicDbContext _context;
        public MessagingMediaRepository(KaypicDbContext context) => _context = context;

        public async Task<IEnumerable<TMessagingMedia>> GetAllAsync() =>
            await _context.MessagingMedias.Include(m => m.Chat).ToListAsync();

        public async Task<TMessagingMedia?> GetByIdAsync(int id) =>
            await _context.MessagingMedias.Include(m => m.Chat)
                                          .FirstOrDefaultAsync(m => m.McmId == id);

        public async Task<TMessagingMedia> AddAsync(TMessagingMedia entity)
        {
            _context.MessagingMedias.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TMessagingMedia> UpdateAsync(TMessagingMedia entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MessagingMedias.FindAsync(id);
            if (entity == null) return false;
            _context.MessagingMedias.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
