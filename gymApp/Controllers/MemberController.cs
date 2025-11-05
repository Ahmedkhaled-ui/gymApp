using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using Microsoft.AspNetCore.Mvc;

namespace gymApp.Controllers
{
    public class MemberController : Controller
    {
        private readonly ImemberService memberService;

        public MemberController(ImemberService memberService)
        {
            this.memberService = memberService;
        }

        public IActionResult Index()
        { 
            var members = memberService.GettAllMember();
            return View(members);
        } 

        public IActionResult MemberDetails(int id)
        {
            var member = memberService.DetailsViewModel(id);
            if (member == null)
                return NotFound();
            return View(member);
        }

        public IActionResult HealthRecord(int id)
        {
            var member = memberService.GetHealthRecord(id);
            if (member == null)
                return NotFound();
            return View(member);
        } 

        public IActionResult UpdateMember(int id)
        { 
            var member = memberService.GetUpdateMember(id);
            if (member == null)
            {
                TempData["MassageSuccess"] = "Member Not Found";

                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public IActionResult UpdateMember(MemberUpdateViewModel input ,[FromRoute] int id)
        { 

            if (!ModelState.IsValid)
                 return View(input);
           
           
                bool result = memberService.UpdateMember(input,id);

                if (result)
                    TempData["MassageSuccess"] = "Member Updated Successfully";
                else
                    TempData["MassageError"] = "Failed to Update Member";

                return RedirectToAction(nameof(Index));
            }

    
        public IActionResult Create() {
            return View();
        
        
        }
        [HttpPost]
        public IActionResult CreateMember(CreatMemberVeiwModel input)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "Check Missing Data");
                return View(nameof(Create), input) ;
            }

          var result = memberService.creatMember(input);


            if (result)

                TempData["MassageSuccess"]= "Member Created Successfully";
            else
                TempData["MassageError"] = "Failed to Create Member";

            return RedirectToAction(nameof(Index));
        }


        public IActionResult Remove(int id)
        {
            var result = memberService.DetailsViewModel(id);
            return View(result);

        }
        [HttpPost]
        public IActionResult RemoveMember(int id)
        {
            var result = memberService.RemoveMember(id);

            if (result)
                TempData["MassageSuccess"] = "Member Deleted Successfully";
            else
                TempData["MassageError"] = " member have active member Ship or plans";
            return RedirectToAction(nameof(Index));

        }
    }
}
