using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using gymmanagementBLL.VeiwModels.MembersViewModels;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Numerics;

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
                           Heigth = memberModel.HealthRecordVeiwModel.Heigth,
                           Weight = memberModel.HealthRecordVeiwModel.Width,
                           Note = memberModel.HealthRecordVeiwModel.note,
                           BloodType= memberModel.HealthRecordVeiwModel.BloodType
                       }



                };
                unitOfWork.GetRepository<Member>().Add(member);
                return unitOfWork.saveChanges() >0;
                 

            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error in createMember: " + ex.Message);

                if (ex.InnerException != null)
                {
                    Console.WriteLine("💥 Inner Exception: " + ex.InnerException.Message);
                }

                Console.WriteLine("StackTrace: " + ex.StackTrace);
                throw;
            }

        }

        public MemberVeiwModel DetailsViewModel(int memberId)
        {

            var plan = unitOfWork.GetRepository<Plans>().GetAll();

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
                DateOfBirth = member.DateOfBirth.ToLongDateString(),
                
                
                
            };

            var MemberShip = unitOfWork.GetRepository<MemberShip>().GetAll(x=>x.MemberId == memberId && x.EndDate > DateTime.Now)
                                             .FirstOrDefault();
            Console.WriteLine($"EndDate: {MemberShip?.EndDate}");

            if (MemberShip is not null)
            {
                var activePlan = unitOfWork.GetRepository<Plans>().GetById(MemberShip.PlanId);

                MemberDatails.PlanName = activePlan?.Name!;
                MemberDatails.StartDate = MemberShip?.createdAt.ToLongDateString()!;
                MemberDatails.EndDate = MemberShip?.EndDate.ToLongDateString()!;



            }
            return MemberDatails;

        }

        public HealthRecordVeiwModel GetHealthRecord(int memberId)
        {
            var member = unitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (member is null)
                return null!;

            var HealthReacordViewModel = new HealthRecordVeiwModel
            {
               BloodType= member.BloodType,
                Heigth= member.Heigth,
                Width= member.Weight,
                note= member.Note
            };

            return HealthReacordViewModel;
        }

        public IEnumerable<MemberVeiwModel> GettAllMember()
        {
            var member = unitOfWork.GetRepository<Member>().GetAll() ?? [];
            if (member == null || !member.Any())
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
                    Photo = string.IsNullOrEmpty( x.Photo) ? "Group 16.svg":x.Photo,
                    DateOfBirth =x.DateOfBirth.ToShortDateString()
                    
                    

                });
                return MemberVeiwModel;

            }
        }

      
        

      

        public MemberUpdateViewModel GetUpdateMember(int memberId)
        {
            var member = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return null!;
            var memberViewModel = new MemberUpdateViewModel { 
            
                buildNumber = member.Address.buildNumber,
                city = member.Address.city,
                street = member.Address.street,
                Email= member.Email,
                Phone= member.Phone,
                Name = member.Name,
                Photo = string.IsNullOrEmpty(member.Photo) ? "Group 16.svg" : member.Photo,






            };

            return memberViewModel;
        }

       

        

        public bool UpdateMember(MemberUpdateViewModel member, int memberId)
        {
              var memberViewModel = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (memberViewModel is null)
                return false;
            var isEmailExist = unitOfWork.GetRepository<Member>()
                   .GetAll(x => x.Email == memberViewModel.Email && x.Id != memberId);

            var isPhoneExist = unitOfWork.GetRepository<Member>()
                 .GetAll(x => x.Phone == memberViewModel.Phone && x.Id != memberId);

            if (isEmailExist.Any() || isPhoneExist.Any())
                return false;

                memberViewModel.Email = member.Email;
            memberViewModel.Phone = member.Phone;
            memberViewModel.Address.buildNumber = member.buildNumber;
            memberViewModel.Address.street = member.street;
            memberViewModel.Address.city = member.city;
            memberViewModel.updatedAt = DateTime.Now;


            unitOfWork.GetRepository<Member>().Update(memberViewModel);
            unitOfWork.saveChanges();

            return true;

        }

        public IEnumerable<PlanSelectViewModel> planSelectViewModels()
        {
            var plan = unitOfWork.GetRepository<Plans>().GetAll();

            if (plan is  null && !plan.Any())
                return [];

            else
            {
                var planViewModel = plan.Select(x => new PlanSelectViewModel
                {
                    Id = x.Id,
                    Name=x.Name
                });
                return planViewModel;
            }
                
                
                }



        public bool AddMemberToplans(int Id, int planId)
        {
            var member = unitOfWork.GetRepository<Member>().GetById(Id);
            if (member is null)
                return false;

            var plan = unitOfWork.GetRepository<Plans>().GetById(planId);
            if (plan is null || !plan.Isactive)
                return false;

            var membership = new MemberShip { 
            
            createdAt=DateTime.Now,
                MemberId=member.Id,
                 PlanId = plan.Id,
                 EndDate = DateTime.Now.AddDays(plan.DurationDay)
                 
               

            };


             unitOfWork.GetRepository<MemberShip>().Add(membership);

            return unitOfWork.saveChanges() > 0;

        }


        public IEnumerable<MemberVeiwModel> GettAllMemberShip()
        {
            var memberShip = unitOfWork.GetRepository<MemberShip>().GetAll();

            if (memberShip is null && !memberShip!.Any())
                return [];


            var membershipViewModel = memberShip!.Select(x => new MemberVeiwModel
            {

                Name = x.Member.Name,
                Id = x.Member.Id,
                Email = x.Member.Email,
                PlanName =x.Plan.Name,
                PlanId = x.Plan.Id,
                DateOfBirth=x.Member.DateOfBirth.ToShortDateString(),
                StartDate=DateTime.Now.ToShortDateString(),
                EndDate =DateTime.Now.AddDays(x.Plan.DurationDay).ToShortDateString(),
                Phone = x.Member.Phone,
                gendar = x.Member.gender.ToString(),
                


            });

            return membershipViewModel;
        }
        public bool RemoveMemberShip(int memberId ,int planId)
        {
            var memberShip = unitOfWork.GetRepository<MemberShip>()
                .GetAll(x => x.MemberId == memberId && x.PlanId == planId)
                .FirstOrDefault(); 
            
            
            if (memberShip is null)
                return false;
            var activeBooking = unitOfWork.GetRepository<Booking>()
               .GetAll(x => x.Id == memberId && x.Session.startDate > DateTime.Now);
            if (activeBooking.Any())
                return false;


            unitOfWork.GetRepository<MemberShip>().Delete(memberShip);
           return unitOfWork.saveChanges()>0;
        }

        public bool RemoveMember(int memberId)
        {
            var memberViewModel = unitOfWork.GetRepository<Member>().GetById(memberId);
            if (memberViewModel is null)
                return false;


            var MemberShip = unitOfWork.GetRepository<MemberShip>()
                .GetAll(x=>x.MemberId ==memberId && x.EndDate.Date > DateTime.Now.Date).FirstOrDefault();

            if (MemberShip is not  null )
                return false;

            var activeBooking = unitOfWork.GetRepository<Booking>()
                 .GetAll(x => x.Id == memberId );
            if (activeBooking.Any())
                return false;


            var memberShip = unitOfWork.GetRepository<MemberShip>().GetAll(x => x.Id == memberId).ToList();

            try
            {
                if (memberShip.Any())
                {
                    memberShip.ForEach(x =>
                    {
                        unitOfWork.GetRepository<MemberShip>().Delete(x);
                    });
                }
                unitOfWork.GetRepository<Member>().Delete(memberViewModel);
                unitOfWork.saveChanges();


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
