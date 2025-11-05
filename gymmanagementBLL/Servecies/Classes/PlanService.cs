using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;
using System.Numerics;

namespace gymmanagementBLL.Servecies.Classes
{
    public class PlanService : IplanService
    {
        private readonly IunitOfWork unitOfWork;

        public PlanService(IunitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

     

        public IEnumerable<PlanViewModel> GetAllPlan()
        {
            var Plan = unitOfWork.GetRepository<Plans>().GetAll();
            var memberShipRepo = unitOfWork.GetRepository<MemberShip>();

            if (Plan is null || !Plan.Any())
                return [];

            var planViewModel = Plan.Select(x => new PlanViewModel
            {
                Id = x.Id,
                Description = x.Description,
                Name = x.Name,
                Price=x.Price.ToString(),
                DurationDays = x.DurationDay.ToString(),
                IsActive = x.Isactive,
                MemberShipActive = memberShipRepo.GetAll(m => m.PlanId == x.Id && m.EndDate > DateTime.Now).Any()

            }); 

            return planViewModel;

        }

        public PlanViewModel GetPlanDetails(int PlanId)
        {
            var planid= unitOfWork.GetRepository<Plans>().GetById(PlanId);

            if (planid == null)
                return null!;
            var planDetailsModel = new PlanViewModel
            {
                Id= planid.Id,
                Description = planid.Description,
                Name = planid.Name,
                Price = planid.Price.ToString(),
                DurationDays = planid.DurationDay.ToString(),
                IsActive = planid.Isactive,

            };
            return planDetailsModel;
        }
        public updatePlansViewModel GetPlanToUpdate(int PlanId)
        {
            var plan = unitOfWork.GetRepository<Plans>().GetById(PlanId);

            if (plan == null || planIsActiveMembership(PlanId))
                return null!;

            return new updatePlansViewModel
            {
                PlanDescription = plan.Description,
                PlanName = plan.Name,
                PlanPrice = plan.Price,
                PlanDurationDays = plan.DurationDay,

            };

        }
        public bool UpdatePlans(int PlanId, updatePlansViewModel updatePlansViewModel)
        {
            try
            {
                var plan = unitOfWork.GetRepository<Plans>().GetById(PlanId);

                if (plan == null || planIsActiveMembership(PlanId))
                    return false;

                var PlanActive = unitOfWork.GetRepository<MemberShip>().GetAll(x => x.PlanId == PlanId);
                if (PlanActive != null && PlanActive.Any())
                    return false;


                plan.Price = updatePlansViewModel.PlanPrice;
                    plan.DurationDay = updatePlansViewModel.PlanDurationDays;
                    plan.Name = updatePlansViewModel.PlanName;
                    plan.Description = updatePlansViewModel.PlanDescription;
                    
                unitOfWork.GetRepository<Plans>().Update(plan);
               return unitOfWork.saveChanges() > 0;


            }
            catch
            {
                return false;
            }
        }


        public bool Activate(int PlanId)
        {
            var plan = unitOfWork.GetRepository<Plans>().GetById(PlanId);

            if (plan == null || planIsActiveMembership(PlanId))
                return false;
            var PlanActive = unitOfWork.GetRepository<MemberShip>().GetAll(x => x.PlanId == PlanId);
            if (PlanActive != null && PlanActive.Any())
                return false;


            plan.Isactive = !plan.Isactive;

            unitOfWork.GetRepository<Plans>().Update(plan);
           return unitOfWork.saveChanges()>0;

        }




        #region HelperMethod
        private bool planIsActiveMembership(int PlanId) {
            return unitOfWork.GetRepository<MemberShip>()
                .GetAll(x=>x.PlanId == PlanId && x.stutes == "Active")
                .Any();
        }

    


        #endregion
    }
}
