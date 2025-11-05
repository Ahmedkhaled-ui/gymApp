using gymManamentDAL.Entites;
using Microsoft.AspNetCore.Identity;

namespace gymManamentDAL.Data.seeding
{
    public static class UserSeeding
    {

        public static bool seedUser(RoleManager<IdentityRole> roleManager , UserManager<AppUser> userManager)
        {
            try
            {

                if (!roleManager.Roles.Any())
                {
                    var roles = new List<IdentityRole>()
                    {
                        new IdentityRole() { Name="SuperAdmin"},
                        new IdentityRole(){ Name="Admin"},
                    };

                    foreach (var item in roles)
                    {
                        if (!roleManager.RoleExistsAsync(item.Name).Result)
                            roleManager.CreateAsync(item).Wait();

                    }
                }



                if (!userManager.Users.Any())
                {

                    var superAdmin = new AppUser
                    {
                        FirstName = "ahmed",
                        LastName = "Khaled",
                        Email = "ahmed@gmail.com",
                        UserName = "ahmedKhaled",
                        PhoneNumber = "01012345678",
                    };

                    userManager.CreateAsync(superAdmin, "Admin@123").Wait();
                    userManager.AddToRoleAsync(superAdmin, "SuperAdmin").Wait();

                }


                return true;
            }




            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
