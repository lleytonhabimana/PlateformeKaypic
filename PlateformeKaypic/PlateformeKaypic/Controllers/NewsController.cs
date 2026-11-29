
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

namespace PlateformeKaypic.Controllers
{
    public class NewsController : Controller
    {
        private readonly KaypicDbContext _context;

        public NewsController(KaypicDbContext context)
        {
            _context = context;
        }

        // GET: /News
        public async Task<IActionResult> Index(
            string? searchTerm,
            DateTime? fromDate,
            DateTime? toDate,
            string? team)
        {
            var query = _context.News
                .Include(n => n.TeamSeason)
                .Include(n => n.Author)
                .AsNoTracking()          // ← optionnel mais recommandé
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(n =>
                    n.NewsTitle.Contains(searchTerm) ||
                    n.NewsBody.Contains(searchTerm));
            }

            if (fromDate.HasValue)
            {
                query = query.Where(n => n.NewsDatePosted >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(n => n.NewsDatePosted <= toDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(team))
            {
                query = query.Where(n =>
                    n.TeamSeason != null &&
                    (n.TeamSeason.TsName.Contains(team) ||
                     n.TeamSeason.TsChatKey.Contains(team)));
            }

            var list = await query
                .OrderByDescending(n => n.NewsDatePosted)
                .ToListAsync();

            return View(list);
        }
    }
}
