using PlateformeKaypic.Models;

namespace PlateformeKaypic.Repositories
{
    public interface IMessagingChatPersonaMessageRepository
    {
        Task<IEnumerable<TMessagingChatPersonaMessage>> GetAllAsync();
        Task<TMessagingChatPersonaMessage?> GetByIdAsync(long id);
        Task<TMessagingChatPersonaMessage> AddAsync(TMessagingChatPersonaMessage entity);
        Task<TMessagingChatPersonaMessage> UpdateAsync(TMessagingChatPersonaMessage entity);
        Task<bool> DeleteAsync(long id);
    }
}
