using Microsoft.AspNetCore.Identity;

namespace gymManamentDAL.Entites
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
