using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

using PlateformeKaypic.Repositories.interfaces;

public class PlayerRepository : IPlayerRepository
{
    private readonly KaypicDbContext _context;

    public PlayerRepository(KaypicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TPlayer>> GetAllAsync()
        => await _context.Players.ToListAsync();

    public async Task<TPlayer?> GetByIdAsync(int id)
        => await _context.Players.FindAsync(id);

    public async Task<TPlayer> AddAsync(TPlayer player)
    {
        _context.Players.Add(player);
        await _context.SaveChangesAsync();
        return player;
    }

    public async Task<TPlayer> UpdateAsync(TPlayer player)
    {
        _context.Players.Update(player);
        await _context.SaveChangesAsync();
        return player;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player == null) return false;

        _context.Players.Remove(player);
        await _context.SaveChangesAsync();
        return true;
    }
}
