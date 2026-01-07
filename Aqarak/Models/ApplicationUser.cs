using Microsoft.AspNetCore.Identity;
namespace Aqarak.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName {  get; set; }
        public ICollection<Property> Properties { get; set; }
        public ICollection<Favorite> Favorites { get; set; }

    }
}
