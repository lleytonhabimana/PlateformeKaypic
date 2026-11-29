using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories.interfaces
{
    public interface IPlayerRepository
    {
        Task<IEnumerable<TPlayer>> GetAllAsync();
        Task<TPlayer?> GetByIdAsync(int id);
        Task<TPlayer> AddAsync(TPlayer player);
        Task<TPlayer> UpdateAsync(TPlayer player);
        Task<bool> DeleteAsync(int id);
    }
}
