using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories
{
    public class NewsRepository : INewsRepository
    {
            private readonly KaypicDbContext _context;
            public NewsRepository(KaypicDbContext context) => _context = context;

            public async Task<IEnumerable<TNews>> GetAllAsync() =>
                await _context.News
                              .Include(n => n.Author)
                              .Include(n => n.TeamSeason)
                              .ToListAsync();

            public async Task<TNews?> GetByIdAsync(int id) =>
                await _context.News
                              .Include(n => n.Author)
                              .Include(n => n.TeamSeason)
                              .FirstOrDefaultAsync(n => n.NewsId == id);
        public async Task<TNews> AddAsync(TNews entity)
        {
            _context.News.Add(entity);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(entity.NewsId); // inclut Author + TeamSeason
        }


        public async Task<TNews> UpdateAsync(TNews entity)
            {
                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return entity;
            }

            public async Task<bool> DeleteAsync(int id)
            {
                var entity = await _context.News.FindAsync(id);
                if (entity == null) return false;

                _context.News.Remove(entity);
                await _context.SaveChangesAsync();
                return true;
            }

        public Task<bool> AuthorExists(int newsAuthorMpId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> TeamSeasonExists(int tsId)
        {
            throw new NotImplementedException();
        }
    }
    }