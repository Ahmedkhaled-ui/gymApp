using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using Microsoft.AspNetCore.Mvc;

namespace gymApp.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ItrainerService trainerService;

        public TrainerController(ItrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        public IActionResult Index()
        { 
            var trainers = trainerService.GetAllTrainer();
            return View(trainers);
        } 

        public IActionResult Create() {   
            
            return View();
        } 

        public IActionResult CreatTrainer(CreatTrainerViewModel input)
        {
            if (!ModelState.IsValid)
                return View("Create", input);


            bool result = trainerService.creatTrainer(input);
            if (result)
                TempData["MassageSuccess"] = "Trainer Created Successfully";
            else
                TempData["MassageError"] = "Trainer Creation Failed";
            return RedirectToAction(nameof(Index));

        } 

        public IActionResult TrainerDetails(int id)
        {
            if (id <= 0)
            {
                TempData["MassageError"] = "Trainer Not Found"
;
                return RedirectToAction(nameof(Index));
            }
            Console.WriteLine("Trainer ID: " + id);

            var trainer = trainerService.trainerDetails(id);

            if (trainer == null)
            {
                TempData["MassageError"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        } 

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["MassageError"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            var trainer = trainerService.GetTrainerUpdate(id);
            if (trainer == null)
            {
                TempData["MassageError"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int id , TrainerUpdateViewModel input)
        {
            if (!ModelState.IsValid)
                return View(input);

            bool result = trainerService.UpdateTrainer(input,id);

            if (result)
            
                TempData["MassageSuccess"] = "Trainer Updated Successfully";
            else
                TempData["MassageError"] = "Trainer Updated Failed";

            return RedirectToAction(nameof(Index));


        }

        [HttpGet]
        public IActionResult Remove(int id)
        {

            var result = trainerService.trainerDetails(id);
           return View(result);
        }


        [HttpPost]
        public IActionResult Remove(int id , TrainerViewModel input)
        {
            bool result = trainerService.removeTrainer(id);
            if (result)
                TempData["MassageSuccess"] = "Trainer Deleted Successfully";
            else
                TempData["MassageError"] = "Trainer Deletion Failed";
            return RedirectToAction(nameof(Index));
        }

    }
}
