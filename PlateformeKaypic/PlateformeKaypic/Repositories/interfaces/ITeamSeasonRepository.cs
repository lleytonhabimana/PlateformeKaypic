using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories.interfaces
{
    public interface ITeamSeasonRepository
    {
        Task<IEnumerable<TTeamSeason>> GetAllAsync();
        Task<TTeamSeason?> GetByIdAsync(int id);
        Task<TTeamSeason> AddAsync(TTeamSeason season);
        Task<TTeamSeason> UpdateAsync(TTeamSeason season);
        Task<bool> DeleteAsync(int id);
    }
}

