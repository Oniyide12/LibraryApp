using Microsoft.AspNetCore.Identity;

namespace LibraryApp.Models
{
    public class ApplicationUser:IdentityUser
    {
        public ICollection<Staff>? Staffs { get; set; }
    }
}
