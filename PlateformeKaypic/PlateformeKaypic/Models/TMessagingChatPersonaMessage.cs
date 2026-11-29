using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlateformeKaypic.Models
{
    public class TMessagingChatPersonaMessage
    {
        [Key]
        public long McpmId { get; set; }

        [ForeignKey("ChatPersona")]
        public int McrId { get; set; }

        [ForeignKey("TeamSeason")]
        public int TsId { get; set; }

        [Required]
        public string McpmMessage { get; set; }

        public long? ReplyToId { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime? EditedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties rendues OPTIONNELLES
        public TMessagingChatPersona? ChatPersona { get; set; }
        public TTeamSeason? TeamSeason { get; set; }
    }
}
