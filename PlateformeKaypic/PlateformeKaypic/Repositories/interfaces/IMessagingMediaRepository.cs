using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories
{
    public interface IMessagingMediaRepository
    {
        Task<IEnumerable<TMessagingMedia>> GetAllAsync();
        Task<TMessagingMedia?> GetByIdAsync(int id);
        Task<TMessagingMedia> AddAsync(TMessagingMedia entity);
        Task<TMessagingMedia> UpdateAsync(TMessagingMedia entity);
        Task<bool> DeleteAsync(int id);
    }
}
