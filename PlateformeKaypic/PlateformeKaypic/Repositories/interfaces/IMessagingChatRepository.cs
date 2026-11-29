using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories.interfaces
{
    public interface IMessagingChatRepository
    {
        Task<IEnumerable<TMessagingChat>> GetAllAsync();
        Task<TMessagingChat?> GetByIdAsync(int id);
        Task<TMessagingChat> AddAsync(TMessagingChat entity);
        Task<TMessagingChat> UpdateAsync(TMessagingChat entity);
        Task<bool> DeleteAsync(int id);
    }

}
