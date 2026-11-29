using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System;

namespace PlateformeKaypic.Models
{
    public class TEvent
    {

        [Key]
        public int EvId { get; set; }

        [Required]
        [StringLength(80)]
        public string Titre { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [Required]
        public DateTime Debut { get; set; }

        public DateTime? Fin { get; set; }

        [StringLength(120)]
        public string? Lieu { get; set; }

        // FK vers la saison d’équipe
        [ForeignKey(nameof(TeamSeason))]
        public int TsId { get; set; }
        [JsonIgnore]
        public TTeamSeason? TeamSeason { get; set; }
    }
  
}
