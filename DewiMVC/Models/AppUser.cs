using Microsoft.AspNetCore.Identity;

namespace DewiMVC.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
