using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

public class ChatService
{
    private readonly KaypicDbContext _context;

    // Doivent correspondre aux IDs réels en BD
    private const int DefaultTeamSeasonId = 1; // TsId que tu as trouvé dans TeamSeasons
    private const int GeneralPersonaId = 1;    // McpId pour salon Général
    private const int ParentsPersonaId = 2;    // McpId pour salon Parents

    public ChatService(KaypicDbContext context)
    {
        _context = context;
    }

    public int GetDefaultTeamSeasonId() => DefaultTeamSeasonId;
    public int GetDefaultGeneralPersonaId() => GeneralPersonaId;
    public int GetDefaultParentsPersonaId() => ParentsPersonaId;

    public int GetPersonaIdForRoom(string roomKey)
    {
        if (string.IsNullOrWhiteSpace(roomKey))
            return GeneralPersonaId;

        var upper = roomKey.ToUpperInvariant();
        if (upper.Contains("PARENTS"))
            return ParentsPersonaId;

        return GeneralPersonaId;
    }

    public async Task SaveMessageAsync(int chatPersonaId, int teamSeasonId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        var msg = new TMessagingChatPersonaMessage
        {
            McrId = chatPersonaId,
            TsId = teamSeasonId,
            McpmMessage = text,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.MessagingChatPersonaMessages.Add(msg);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TMessagingChatPersonaMessage>> GetLastMessagesAsync(
        int teamSeasonId,
        int? chatPersonaId,
        int count)
    {
        var query = _context.MessagingChatPersonaMessages
                            .Where(m => m.TsId == teamSeasonId);

        if (chatPersonaId.HasValue)
        {
            query = query.Where(m => m.McrId == chatPersonaId.Value);
        }

        var list = await query
            .OrderByDescending(m => m.CreatedAt)
            .Take(count)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();

        return list;
    }
}
