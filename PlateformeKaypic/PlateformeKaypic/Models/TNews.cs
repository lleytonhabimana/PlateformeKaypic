using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace PlateformeKaypic.Models
{
    public class TNews
    {
        [Key]
        public int NewsId { get; set; }

        [ForeignKey("TeamSeason")]
        public int TsId { get; set; }

        [Required, StringLength(10)]
        public string NewsStatus { get; set; } = "active";

        [Required, StringLength(160)]
        public string NewsTitle { get; set; }

        [Required]
        public string NewsBody { get; set; }

        public DateTime NewsDatePosted { get; set; } = DateTime.UtcNow;
        public DateTime? NewsDateStart { get; set; }
        public DateTime? NewsDateEnd { get; set; }

        [Required]
        public char NewsMediaCategory { get; set; } = 'n'; // i=image, v=video, n=none

        [StringLength(400)]
        public string NewsMediaUrl { get; set; }

        [ForeignKey("Author")]
        public int NewsAuthorMpId { get; set; }

        // Relations
        [JsonIgnore]
        public TTeamSeason? TeamSeason { get; set; }
        [JsonIgnore]
        public TMessagingPersona? Author { get; set; }
    }
}
