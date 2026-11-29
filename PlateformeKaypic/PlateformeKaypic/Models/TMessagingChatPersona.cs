using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlateformeKaypic.Models
{
    public class TMessagingChatPersona
    {
        [Key]
        public int McpId { get; set; }

        [ForeignKey("Chat")]
        public int McId { get; set; }

        [ForeignKey("TeamSeason")]
        public int TsId { get; set; }

        [ForeignKey("Persona")]
        public int MpId { get; set; }

        [Required, StringLength(10)]
        public string McpStatus { get; set; } = "active";

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Propriétés de navigation rendues facultatives
        public TMessagingChat? Chat { get; set; }
        public TTeamSeason? TeamSeason { get; set; }
        public TMessagingPersona? Persona { get; set; }
        public ICollection<TMessagingChatPersonaMessage> Messages { get; set; }
            = new List<TMessagingChatPersonaMessage>();
    }
}
