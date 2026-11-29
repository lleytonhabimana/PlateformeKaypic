using System.ComponentModel.DataAnnotations;

namespace PlateformeKaypic.Models
{

    public class TTeamManager
    {
        [Key]
        public int TmId { get; set; }

        [Required, StringLength(80)]
        public string TmFName { get; set; }

        [Required, StringLength(80)]
        public string TmLName { get; set; }

        [Required, StringLength(120)]
        public string TmEmail { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
