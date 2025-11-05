using gymmanagementBLL.Servecies.interfaces;
using GymManagementBLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace gymApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService accountService;

        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel input)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Login");

           var user =  accountService.CheackLoginUser(input);

            if (user is not null)
    
                return RedirectToAction("Index", "Home");


            return View(input);
        }
    }
}
