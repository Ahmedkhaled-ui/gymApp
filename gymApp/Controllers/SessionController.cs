using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gymApp.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        public IActionResult Index()
        {
            var session = sessionService.GetAllSession();
            return View(session);
        }


        public IActionResult Details(int id)
        {
            var sessionDetails = sessionService.GetSessionById(id);
            if (sessionDetails is null)
            {
                TempData["MassageError"] = "Session Not Found!";

                return RedirectToAction(nameof(Index));


            }


            return View(sessionDetails);
        }


        public IActionResult Create()
        {
            
            loadCategoryData();
            loadTrainerData();
            return View();


        } 
        [HttpPost]
        public IActionResult Create(creatSessionViewModel input)
        {
            if (!ModelState.IsValid)
            {
                loadCategoryData();
                loadTrainerData();
                return View(nameof(Create),input);
            }

            bool result = sessionService.CreatSessions(input);

            if (result)
                TempData["MassageSuccess"] = "Session Created Successfully";
            else
                TempData["MassageError"] = "Session Creation Failed";
          
            return RedirectToAction(nameof(Index));


        }
        public IActionResult Edit(int id)
        {
            var session = sessionService.GetSesionForUpdate(id);
            loadTrainerData();

            return View(session);  
        }
        [HttpPost]
        public IActionResult Edit( [FromRoute]int id, UpdateSessionsVeiwModel input)
        {
            if (!ModelState.IsValid)
            {
                TempData["MassageError"] = "Data Failed";

                return RedirectToAction(nameof(Index));
                
            }

            bool result = sessionService.UpdateSession(input,id);

            if (result)
                TempData["MassageSuccess"] = "Session Updated Successfully";
            else
                TempData["MassageError"] = "Session Updated Failed";

            return RedirectToAction(nameof(Index));


        } 


        public IActionResult Remove(int id)
        {
            var result = sessionService.RemoveSession(id);

            if (result)
                TempData["MassageSuccess"] = "Session Removed Successfully";
            else
                TempData["MassageError"] = "Session Removed Failed";

            return RedirectToAction(nameof(Index));

        }
        #region HelperMethod
        private bool loadTrainerData()
        {
            var trainers = sessionService.GetAllTrainersForSelect();
            if (trainers == null || !trainers.Any())
                return false;
            ViewBag.Trainers = new SelectList(trainers , "Id" , "Name");
            return true;
        } 

        private bool loadCategoryData()
        {
            var categories = sessionService.GetAllCategoriesForSelect();
            if (categories == null || !categories.Any())
                return false;
            ViewBag.categories = new SelectList(categories, "Id", "CategoryName");
            return true;
        }
        #endregion
    }
}
