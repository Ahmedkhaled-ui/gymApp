using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using Microsoft.AspNetCore.Mvc;

namespace gymApp.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanService planService;

        public PlanController(IplanService planService)
        {
            this.planService = planService;
        }

        public IActionResult Index()
        {
            var plans = planService.GetAllPlan();
            return View(plans);
        } 

        public IActionResult Details(int id)
        {
            var planDetails = planService.GetPlanDetails(id);
            if (planDetails is null)
            {
                TempData["MassageError"] = "Plan Not Found!";

                return RedirectToAction(nameof(Index));
            }

            return View(planDetails);
        }


        public IActionResult Edit(int id)
        { 

            var plan = planService.GetPlanToUpdate(id);
            if (plan is null)
            {
                TempData["MassageError"] = "Plan Not Found!";

                return RedirectToAction(nameof(Index));
            } 

            return View(plan);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int id , updatePlansViewModel input)
        {

            if (!ModelState.IsValid)
            {
                TempData["MassageError"] = "Data Not Rigth!";

                return View(input);
            }

            bool result = planService.UpdatePlans(id, input);
            if (result)

                TempData["SuccessMessage"] = "Plan Updated Successfully";
            else
                TempData["ErrorMessage"] = "Plan Updated Failed";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Active(int id) { 
        
        var planActive = planService.Activate(id);

            if (planActive)

                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof(Index));
        }


    }
    }

