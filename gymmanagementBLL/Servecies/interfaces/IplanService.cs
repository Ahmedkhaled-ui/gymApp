using gymmanagementBLL.VeiwModels;

namespace gymmanagementBLL.Servecies.interfaces
{
    public interface IplanService
    {

        IEnumerable<PlanViewModel> GetAllPlan();
        PlanViewModel GetPlanDetails(int PlanId);
        bool UpdatePlans(int PlanId , updatePlansViewModel updatePlansViewModel);
        updatePlansViewModel GetPlanToUpdate(int PlanId);
        bool Activate(int PlanId);
    }
}
