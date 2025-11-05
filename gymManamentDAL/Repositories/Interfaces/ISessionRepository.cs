using gymManamentDAL.Entites;

namespace gymManamentDAL.Repositories.Interfaces
{
    public interface ISessionRepository : IRepository<Sessions>
    {
        IEnumerable<Sessions> GetAllSessionWithTrainerAndCategory();
        //IEnumerable<Sessions> GetAllSessionBooking();
        Sessions GetSessionWithTrainerAndCategory(int sessionId);

        int countOfBookedSession(int sessionId);
    }
}
