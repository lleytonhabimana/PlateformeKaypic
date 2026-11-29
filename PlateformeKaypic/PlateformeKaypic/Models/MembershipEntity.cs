namespace PlateformeKaypic.Models
{
    public class MembershipEntity
    {
        public int Id { get; set; }
        public string? Membership { get; set; }
        public long Quantity { get; set; }
        public long Rate { get; set; }
        public string? ImagePath { get; set; }
        public ICollection<Users>? Users { get; set; }
    }
}
