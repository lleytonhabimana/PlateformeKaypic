using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlateformeKaypic.Models
{
    public class TMessagingMedia
    {
        [Key]
        public int McmId { get; set; }

        [ForeignKey("Chat")]
        public int McId { get; set; }

        [ForeignKey("TeamSeason")]
        public int TsId { get; set; }

        [Required]
        public char McmMediaCategory { get; set; } // i=image, v=video, f=file

        [Required, StringLength(400)]
        public string McmUrl { get; set; }

        // Persona qui a créé le média
        [ForeignKey("Persona")]
        public int CreatedByMpId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public TMessagingChat? Chat { get; set; }

        [JsonIgnore]
        public TTeamSeason? TeamSeason { get; set; }

        [JsonIgnore]
        public TMessagingPersona? Persona { get; set; }
    }
}
