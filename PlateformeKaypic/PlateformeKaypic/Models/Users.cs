using Microsoft.AspNetCore.Identity;
namespace PlateformeKaypic.Models
{
    public class Users : IdentityUser
    { 
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public byte[]? ProfilePicture { get; set; }
        public int? MembershipId { get; set; }
        public MembershipEntity? Membership { get; set; }
    }
}
