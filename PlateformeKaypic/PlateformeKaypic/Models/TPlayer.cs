using System.ComponentModel.DataAnnotations;

namespace PlateformeKaypic.Models
{
    public class TPlayer
    {
        [Key]
        public int PlayerId { get; set; }

        [Required, StringLength(80)]
        public string PlayerFName { get; set; }

        [Required, StringLength(80)]
        public string PlayerLName { get; set; }

        [StringLength(120)]
        public string PlayerEmail { get; set; }

        [StringLength(80)]
        public string PlayerGuardianFName { get; set; }

        [StringLength(80)]
        public string PlayerGuardianLName { get; set; }

        [StringLength(120)]
        public string PlayerGuardianEmail { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
