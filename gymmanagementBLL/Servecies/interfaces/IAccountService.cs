using GymManagementBLL.ViewModels;
using gymManamentDAL.Entites;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface IAccountService
    {
        AppUser? CheackLoginUser(LoginViewModel input);
    }
}
