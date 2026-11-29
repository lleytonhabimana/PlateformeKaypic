using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlateformeKaypic.Models
{
    public class TMessagingChat
    {
        [Key]
        public int McId { get; set; }

        [ForeignKey("TeamSeason")]
        public int TsId { get; set; }

        [Required, StringLength(10)]
        public string McStatus { get; set; } = "active";

        [StringLength(160)]
        public string? McTitle { get; set; }

        [ForeignKey("Creator")]
        public int CreatedByMpId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relations de navigation (pas exigées dans le JSON)
        [JsonIgnore]
        public TTeamSeason? TeamSeason { get; set; }

        [JsonIgnore]
        public TMessagingPersona? Creator { get; set; }

        [JsonIgnore]
        public ICollection<TMessagingChatPersona> ChatPersonas { get; set; } = new List<TMessagingChatPersona>();

        [JsonIgnore]
        public ICollection<TMessagingMedia> Medias { get; set; } = new List<TMessagingMedia>();

    }
}
