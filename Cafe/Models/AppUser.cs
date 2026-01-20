using Microsoft.AspNetCore.Identity;

namespace Cafe.Models
{
    public class AppUser: IdentityUser
    {
        public string FullName { get; set; }
    }
}
