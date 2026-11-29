using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using PlateformeKaypic.Repositories.interfaces;

namespace PlateformeKaypic.Repositories
{
    public class TeamManagerRepository : ITeamManagerRepository
    {
        private readonly KaypicDbContext _context;

        public TeamManagerRepository(KaypicDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TTeamManager>> GetAllAsync()
            => await _context.TeamManagers.ToListAsync();

        public async Task<TTeamManager?> GetByIdAsync(int id)
            => await _context.TeamManagers.FindAsync(id);

        public async Task<TTeamManager> AddAsync(TTeamManager manager)
        {
            _context.TeamManagers.Add(manager);
            await _context.SaveChangesAsync();
            return manager;
        }

        public async Task<TTeamManager?> UpdateAsync(TTeamManager manager)
        {
            // 1. On va chercher le manager existant
            var existing = await _context.TeamManagers.FindAsync(manager.TmId);
            if (existing == null)
            {
                // Rien à mettre à jour -> on renverra null au contrôleur
                return null;
            }

            // 2. On met à jour seulement les champs scalaires
            existing.TmFName = manager.TmFName;
            existing.TmLName = manager.TmLName;
            existing.TmEmail = manager.TmEmail;
            existing.CreatedAt = manager.CreatedAt;

            // 3. On sauvegarde
            await _context.SaveChangesAsync();

            return existing;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var manager = await _context.TeamManagers.FindAsync(id);
            if (manager == null) return false;

            _context.TeamManagers.Remove(manager);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
