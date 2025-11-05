using gymmanagementBLL.Servecies.interfaces;
using GymManagementBLL.ViewModels;
using gymManamentDAL.Entites;
using Microsoft.AspNetCore.Identity;

namespace gymmanagementBLL.Servecies.Classes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> userManager;

        public AccountService(UserManager<AppUser> userManager)
        {
            this.userManager = userManager;
        }

        public AppUser? CheackLoginUser(LoginViewModel input)
        {
            var user = userManager.FindByEmailAsync(input.Email).Result;

            var passWord = userManager.CheckPasswordAsync(user, input.Password).Result;

            
                return passWord ? user : null;
          
        }
    }
}
