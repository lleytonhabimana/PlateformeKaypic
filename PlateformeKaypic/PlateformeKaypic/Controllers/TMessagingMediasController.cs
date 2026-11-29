using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;

namespace PlateformeKaypic.Controllers
{
    [Route("Media")]
    public class MediaController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly KaypicDbContext _context;

        // Ids “en dur” pour la démo (à aligner avec ce que tu as en BD)
        private const int DefaultTeamSeasonId = 5; // TsId = 5 (U16 2025)
        private const int GeneralChatId = 1;       // McId du chat "Général – U16 2025"
        private const int ParentsChatId = 2;       // McId du chat "Parents – U16 2025"
        private const int DefaultPersonaId = 2;    // MpId de ton persona de test

        public MediaController(IWebHostEnvironment env, KaypicDbContext context)
        {
            _env = env;
            _context = context;
        }

        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(IFormFile file, string roomName)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Aucun fichier reçu.");
            }

            // 1) Sauvegarde physique du fichier dans wwwroot/uploads/chat
            var uploadsRootFolder = Path.Combine(_env.WebRootPath, "uploads", "chat");
            if (!Directory.Exists(uploadsRootFolder))
            {
                Directory.CreateDirectory(uploadsRootFolder);
            }

            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsRootFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // URL publique à utiliser dans le chat
            var relativeUrl = $"/uploads/chat/{fileName}";

            // 2) Déterminer la catégorie de média
            char category = 'f';
            var extLower = extension.ToLowerInvariant();

            if (extLower == ".png" || extLower == ".jpg" || extLower == ".jpeg" || extLower == ".gif" || extLower == ".webp")
            {
                category = 'i'; // image
            }
            else if (extLower == ".mp4" || extLower == ".mov" || extLower == ".avi" || extLower == ".mkv")
            {
                category = 'v'; // vidéo
            }

            // 3) Choisir le McId selon le salon (groupe SignalR)
            int mcId = GeneralChatId;
            if (!string.IsNullOrEmpty(roomName) &&
                roomName.EndsWith("-PARENTS", StringComparison.OrdinalIgnoreCase))
            {
                mcId = ParentsChatId;
            }

            // 4) Enregistrer dans TMessagingMedia
            var media = new TMessagingMedia
            {
                McId = mcId,
                TsId = DefaultTeamSeasonId,
                McmMediaCategory = category,
                McmUrl = relativeUrl,
                CreatedByMpId = DefaultPersonaId,
                CreatedAt = DateTime.UtcNow
            };

            _context.MessagingMedias.Add(media);
            await _context.SaveChangesAsync();

            // 5) Retour JSON pour le JavaScript du chat
            return Json(new
            {
                url = relativeUrl,
                category = category.ToString()
            });
        }
    }
}