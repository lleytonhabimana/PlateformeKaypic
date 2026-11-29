using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories
{
    public interface INewsRepository
    {
        Task<IEnumerable<TNews>> GetAllAsync();
        Task<TNews?> GetByIdAsync(int id);
        Task<TNews> AddAsync(TNews entity);
        Task<TNews> UpdateAsync(TNews entity);
        Task<bool> DeleteAsync(int id);
        Task<bool> AuthorExists(int newsAuthorMpId);
        Task<bool> TeamSeasonExists(int tsId);
    }
}
