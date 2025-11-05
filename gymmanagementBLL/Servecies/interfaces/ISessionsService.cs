using gymmanagementBLL.VeiwModels;
using gymmanagementBLL.VeiwModels.sessionViewModels;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSession();
        SessionViewModel GetSessionById(int id);
        bool CreatSessions(creatSessionViewModel creatSessionViewModel);
        bool UpdateSession(UpdateSessionsVeiwModel updateSessionsVeiwModel , int SessionID);
        UpdateSessionsVeiwModel GetSesionForUpdate(int sessionId);
        bool RemoveSession(int sessionId);
        IEnumerable<TrainerSelectViewModel> GetAllTrainersForSelect();
        IEnumerable<CategorySelectViewModel> GetAllCategoriesForSelect();
        IEnumerable<MemberSelectViewModel> GetAllMemberForSelect();




    }
}
