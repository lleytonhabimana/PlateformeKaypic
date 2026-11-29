using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlateformeKaypic.Models
{
    public class TMessagingPersona
    {
        [Key]
        public int MpId { get; set; }

        [ForeignKey("TeamSeason")]
        public int TsId { get; set; }

        [Required, StringLength(2)]
        public string MpStatus { get; set; } = "ac";

        [Required, StringLength(12)]
        public string MpCategory { get; set; } // participant, parent, teammanager

        [Required, StringLength(120)]
        public string MpEmail { get; set; }

        [Required, StringLength(80)]
        public string MpLName { get; set; }

        [Required, StringLength(80)]
        public string MpFName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 🔹 Navigation properties marquées comme nullable + collections initialisées
        [JsonIgnore]
        public TTeamSeason? TeamSeason { get; set; }
        [JsonIgnore]

        public ICollection<TMessagingChat> CreatedChats { get; set; } = new List<TMessagingChat>();
        [JsonIgnore]
        public ICollection<TNews> AuthoredNews { get; set; } = new List<TNews>();
        [JsonIgnore]
        public ICollection<TMessagingChatPersona> ChatPersonas { get; set; } = new List<TMessagingChatPersona>();
        [JsonIgnore]
        public ICollection<TMessagingMedia> Medias { get; set; } = new List<TMessagingMedia>();
    }
}
