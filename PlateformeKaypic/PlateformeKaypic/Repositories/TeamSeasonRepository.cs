using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;



namespace PlateformeKaypic.Repositories
{
    public class TeamSeasonRepository : ITeamSeasonRepository
    {
        private readonly KaypicDbContext _context;

        public TeamSeasonRepository(KaypicDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TTeamSeason>> GetAllAsync()
        {
            return await _context.TeamSeasons
                .Include(ts => ts.Personas)
                .Include(ts => ts.Chats)
                .Include(ts => ts.News)
                .Include(ts => ts.Medias)
                .Include(ts => ts.Messages)
                .ToListAsync();
        }


        public async Task<TTeamSeason?> GetByIdAsync(int id)
            => await _context.TeamSeasons.FindAsync(id);

        public async Task<TTeamSeason> AddAsync(TTeamSeason season)
        {
            _context.TeamSeasons.Add(season);
            await _context.SaveChangesAsync();
            return season;
        }

        public async Task<TTeamSeason> UpdateAsync(TTeamSeason season)
        {
            _context.TeamSeasons.Update(season);
            await _context.SaveChangesAsync();
            return season;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var season = await _context.TeamSeasons.FindAsync(id);
            if (season == null) return false;

            _context.TeamSeasons.Remove(season);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
