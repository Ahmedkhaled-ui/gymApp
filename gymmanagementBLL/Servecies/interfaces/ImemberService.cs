using gymmanagementBLL.VeiwModels.MemberVeiwModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface ImemberService
    {
        IEnumerable<MemberVeiwModel> GettAllMember();
        bool creatMember(CreatMemberVeiwModel memberModel);
        bool UpdateMember(MemberUpdateViewModel member, int memberId);
        bool RemoveMember(int memberId);

        MemberVeiwModel DetailsViewModel(int memberId);
        HealthRecordVeiwModel GetHealthRecord(int memberId);
        MemberUpdateViewModel GetUpdateMember(int memberId);

    }
}
