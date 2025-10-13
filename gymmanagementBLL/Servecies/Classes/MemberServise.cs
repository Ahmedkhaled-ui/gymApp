using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels.MemberVeiwModel;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;

namespace gymmanagementBLL.Servecies.Classes
{
    public class MemberServise : ImemberService
    {
        private readonly IunitOfWork unitOfWork;

        public MemberServise(IunitOfWork unitOfWork )
           
        {
            this.unitOfWork = unitOfWork;
        }

        public bool creatMember(CreatMemberVeiwModel memberModel)
        {
            try
            {
                if(isEmailExist(memberModel.Email))
                    return false;
                if(isPhoneExist(memberModel.Phone))
                    return false;

                var member = new Member
                {
                    Name = memberModel.Name,
                    Email = memberModel.Email,
                    Phone = memberModel.Phone,
                    gender = memberModel.Gender,
                    DateOfBirth = memberModel.DateOFBirth,

                 

                    Address = new address
                    {
                        buildNumber = memberModel.buildNumber,
                        city = memberModel.city,
                        street = memberModel.street,
                    },

                       HealthRecord = new HealthRecord
                       {
                           Heigth = memberModel.HealthRecordVeiwModel.Height,
                           Weight = memberModel.HealthRecordVeiwModel.Width,
                           Note = memberModel.HealthRecordVeiwModel.note,
                       }



                };
                unitOfWork.GetRepository<Member>().Add(member);
                return true;

            }
            catch 
            {
                return false;
            }

        }

        public MemberVeiwModel DetailsViewModel(int memberId)
        {
         var member = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return null;
            var MemberDatails = new MemberVeiwModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                gendar = member.gender.ToString(),
                Phone = member .Phone,
                Photo = member.Photo,
                Adress= FormatAdress(member.Address),

                
            };

            var MemberShip = unitOfWork.GetRepository<MemberShip>().GetAll(x=>x.Id == memberId && x.stutes == "Active")
                                             .FirstOrDefault();
            if (MemberShip is not null)
            {
                var activePlan = unitOfWork.GetRepository<Plans>().GetById(MemberShip.Id);

                MemberDatails.PlanName = activePlan?.Name!;
                MemberDatails.StartDate = MemberShip?.createdAt.ToLongDateString()!;
                MemberDatails.EndDate = MemberShip?.EndDate.ToLongDateString()!;



            }
            return MemberDatails;

        }

        public HealthRecordVeiwModel GetHealthRecord(int memberId)
        {
            var member = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return null;

            var HealthReacordViewModel = new HealthRecordVeiwModel
            {
                Height = member.HealthRecord.Heigth,
                Width = member.HealthRecord.Weight,
                BloodType = member.HealthRecord.BloodType,
                note = member.HealthRecord.Note,
            };

            return HealthReacordViewModel;
        }

        public IEnumerable<MemberVeiwModel> GettAllMember()
        {
            var member = unitOfWork.GetRepository<Member>().GetAll() ?? [];
            if (member == null || member.Any())
                return [];
            else
            {
                var MemberVeiwModel = member.Select(x => new MemberVeiwModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    gendar = x.gender.ToString(),
                    Phone = x.Phone,
                    Photo = x.Photo

                });
                return MemberVeiwModel;

            }
        }

        public MemberUpdateViewModel GetUpdateMember(int memberId)
        {
            var member = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return null;
            var memberViewModel = new MemberUpdateViewModel { 
            
                buildNumber = member.Address.buildNumber,
                city = member.Address.city,
                street = member.Address.street,
                Email= member.Email,
                Phone= member.Phone,
                Name = member.Name,
                Photo=member.Photo

                


                 
            
            };

            return memberViewModel;
        }

       

        

        public bool UpdateMember(MemberUpdateViewModel member, int memberId)
        {
              var memberViewModel = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (memberViewModel is null)
                return false;
            if (isEmailExist(memberViewModel.Email))
           return false;
            if (isPhoneExist(memberViewModel.Phone))
                return false;

            memberViewModel.Email = member.Email;
            memberViewModel.Phone = member.Phone;
            memberViewModel.Address.buildNumber = member.buildNumber;
            memberViewModel.Address.street = member.street;
            memberViewModel.Address.city = member.city;
            memberViewModel.updatedAt = DateTime.Now;


            unitOfWork.GetRepository<Member>().Update(memberViewModel);
            return true;

        }


        public bool RemoveMember(int memberId)
        {
            var memberViewModel = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (memberViewModel is null)
                return false;

            var activeBooking = unitOfWork.GetRepository<Booking>()
                 .GetAll(x => x.Id == memberId && x.Session.startDate > DateTime.Now);
            if (activeBooking.Any())
                return false;


            var memberShip = unitOfWork.GetRepository<Member>().GetAll(x => x.Id == memberId).ToList();

            try
            {
                if (memberShip.Any())
                {
                    memberShip.ForEach(x =>
                    {
                        unitOfWork.GetRepository<Member>().Delete(x);
                    });
                }
                unitOfWork.GetRepository<Member>().Delete(memberViewModel);

                return true;

            }
            catch
            {
                return false;

            }
        }


        #region Helper Method
        private string FormatAdress(address address)
        {
            if (address == null)
                return "n/a";
            return $"{address.buildNumber} , {address.city} , {address.street}";
        }
        private bool isEmailExist(string email)
        {
            var existingMember = unitOfWork.GetRepository<Member>().GetAll(x=> x.Email == email);
            return existingMember != null && existingMember.Any();

        }
        private bool isPhoneExist(string phone)
        {
            var existingMember = unitOfWork.GetRepository<Member>().GetAll(x => x.Email == phone);
            return existingMember != null && existingMember.Any();

        }


        #endregion
    }
}
