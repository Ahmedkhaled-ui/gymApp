using gymmanagementBLL.VeiwModels;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface IBookingService
    {
        IEnumerable<SessionViewModel> getAllSessions();

        bool CreateBooking(CreateBooking input);
        bool CancelBooking(int memberId, int sessionID);

        IEnumerable<GetMembersForSelect> getAllMemberForSelect(int sessionId);
        IEnumerable<BooKingViewModel> getAllMemberBooking(int sessionId);


    }
}
