using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PlateformeKaypic.Models;
using PlateformeKaypic.Services;

namespace PlateformeKaypic.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ChatService _chatService;

        public HomeController(ILogger<HomeController> logger, ChatService chatService)
        {
            _logger = logger;
            _chatService = chatService;
        }

        public IActionResult Index()
        {
            // On utilise maintenant Identity (pas la Session) pour le nom
            var username = User.Identity?.Name ?? "Invité";
            ViewBag.UserName = username;

            // Affiche la vue Views/Home/Index.cshtml
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Chat temps réel, avec filtrage de l’historique par salon (general / parents).
        /// URL : /Home/Chat             => salon général
        ///        /Home/Chat?room=parents => salon parents
        /// </summary>
        public async Task<IActionResult> Chat(string? room)
        {
            // On utilise Identity : si pas connecté → redirection vers la page de login Identity
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                return Redirect("/Identity/Account/Login");
            }

            ViewBag.UserName = username;

            // Saison par défaut (TsId = 5 pour ton U16 2025)
            var teamSeasonId = _chatService.GetDefaultTeamSeasonId();

            int personaId;
            string currentRoomKey;
            string currentRoomName;

            // On choisit le salon en fonction du paramètre "room"
            if (string.Equals(room, "parents", StringComparison.OrdinalIgnoreCase))
            {
                personaId = _chatService.GetDefaultParentsPersonaId();
                currentRoomKey = $"TS-{teamSeasonId}-PARENTS";
                currentRoomName = "Parents – U16 2025";
            }
            else
            {
                // par défaut : général
                personaId = _chatService.GetDefaultGeneralPersonaId();
                currentRoomKey = $"TS-{teamSeasonId}-GENERAL";
                currentRoomName = "Général – U16 2025";
            }

            // On charge les 30 derniers messages de CE salon pour cette saison
            var recentMessages = await _chatService.GetLastMessagesAsync(
                teamSeasonId,
                personaId,
                30
            );

            // On passe aux vues ces infos pour initialiser la UI et le JS
            ViewBag.CurrentRoomKey = currentRoomKey;
            ViewBag.CurrentRoomName = currentRoomName;

            return View(recentMessages);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
