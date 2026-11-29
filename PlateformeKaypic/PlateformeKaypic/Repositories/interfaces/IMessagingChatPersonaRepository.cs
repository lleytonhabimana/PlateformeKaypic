using PlateformeKaypic.Models;

public interface IMessagingChatPersonaRepository
{
    Task<IEnumerable<TMessagingChatPersona>> GetAllAsync();
    Task<TMessagingChatPersona?> GetByIdAsync(int id);
    Task<TMessagingChatPersona> AddAsync(TMessagingChatPersona entity);
    Task<TMessagingChatPersona> UpdateAsync(TMessagingChatPersona entity);
    Task<bool> DeleteAsync(int id);
}
