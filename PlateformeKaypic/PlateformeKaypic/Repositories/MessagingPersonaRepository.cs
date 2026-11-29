using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;


namespace PlateformeKaypic.Repositories
{
    public class MessagingPersonaRepository : IMessagingPersonaRepository
    {
        private readonly KaypicDbContext _context;
        public MessagingPersonaRepository(KaypicDbContext context) => _context = context;

        public async Task<IEnumerable<TMessagingPersona>> GetAllAsync() =>
            await _context.MessagingPersonas.Include(p => p.TeamSeason).ToListAsync();

        public async Task<TMessagingPersona?> GetByIdAsync(int id) =>
            await _context.MessagingPersonas.Include(p => p.TeamSeason)
                                            .FirstOrDefaultAsync(p => p.MpId == id);

        public async Task<TMessagingPersona> AddAsync(TMessagingPersona entity)
        {
            _context.MessagingPersonas.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TMessagingPersona> UpdateAsync(TMessagingPersona entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MessagingPersonas.FindAsync(id);
            if (entity == null) return false;
            _context.MessagingPersonas.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
