using gymmanagementBLL.Servecies.interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gymApp.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly ImemberService memberService;

        public MemberShipController(ImemberService memberService )
        {
            this.memberService = memberService;
        }

        public IActionResult Index()
        {

            var memberShip = memberService.GettAllMemberShip();
            return View(memberShip);
        }

        public IActionResult Create() {
            GetAllMember();
            GetAllPlan();

            return View();
        }

        [HttpPost]
        public IActionResult Create(int Id , int PlanId)

        {
            GetAllMember();
            GetAllPlan();
            if (!ModelState.IsValid)
            {
                TempData["MassageError"] = "Data Failed";

                return RedirectToAction(nameof(Index));

            }


            bool result = memberService.AddMemberToplans(Id, PlanId);
            if (result)
                TempData["MassageSuccess"] = "Session Updated Successfully";
            else
                TempData["MassageError"] = "Session Updated Failed";

            return RedirectToAction(nameof(Index));



        } 

        public IActionResult Remove(int id , int PlanId)
        {

            var result = memberService.RemoveMemberShip(id, PlanId);

            if (result)
                TempData["MassageSuccess"] = "Member Deleted Successfully";
            else
                TempData["MassageError"] = "Member Deletion Failed";
            return RedirectToAction(nameof(Index));
        }



        #region HelperMethod
        private bool GetAllMember()
        {
            var member = memberService.GettAllMember();
            if (member != null && member.Any())
            {
                ViewBag.Member = new SelectList( member, "Id", "Name");

                return true;
            }
            return false;
        }

        private bool GetAllPlan()
        {
            var plan = memberService.planSelectViewModels();
            if (plan != null && plan.Any())
            {
                ViewBag.Plan = new SelectList(plan, "Id", "Name");

                return true;
            }
            return false;
        }
        #endregion
    }
}
