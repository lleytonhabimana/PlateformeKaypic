using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories.interfaces
{
    public interface IMessagingPersonaRepository
    {
        Task<IEnumerable<TMessagingPersona>> GetAllAsync();
        Task<TMessagingPersona?> GetByIdAsync(int id);
        Task<TMessagingPersona> AddAsync(TMessagingPersona entity);
        Task<TMessagingPersona> UpdateAsync(TMessagingPersona entity);
        Task<bool> DeleteAsync(int id);
    }
}