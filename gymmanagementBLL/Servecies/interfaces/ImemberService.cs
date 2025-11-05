using gymmanagementBLL.VeiwModels;
using gymmanagementBLL.VeiwModels.MembersViewModels;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface ImemberService
    {
        IEnumerable<MemberVeiwModel> GettAllMember();
        IEnumerable<MemberVeiwModel> GettAllMemberShip();

        bool creatMember(CreatMemberVeiwModel memberModel);
        bool UpdateMember(MemberUpdateViewModel member, int memberId);
        bool RemoveMember(int memberId);
        bool RemoveMemberShip(int memberId, int planId);

        bool AddMemberToplans(int Id , int planId);

        MemberVeiwModel DetailsViewModel(int memberId);

        HealthRecordVeiwModel GetHealthRecord(int memberId);
        MemberUpdateViewModel GetUpdateMember(int memberId);
        IEnumerable<PlanSelectViewModel> planSelectViewModels();

    }
}
