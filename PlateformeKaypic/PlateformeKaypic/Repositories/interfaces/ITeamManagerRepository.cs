using PlateformeKaypic.Models;


namespace PlateformeKaypic.Repositories.interfaces
    {

        public interface ITeamManagerRepository
        {
            Task<IEnumerable<TTeamManager>> GetAllAsync();
            Task<TTeamManager?> GetByIdAsync(int id);
            Task<TTeamManager> AddAsync(TTeamManager manager);
            Task<TTeamManager> UpdateAsync(TTeamManager manager);
            Task<bool> DeleteAsync(int id);
        }
    }

