using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gymApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService bookingService;

        public BookingController(IBookingService bookingService)
        {
            this.bookingService = bookingService;
        }

        public IActionResult Index()
        {
            var session = bookingService.getAllSessions();

            return View(session);
        }

        public IActionResult GetMembersForSession(int id)
        {
            var memberBooking = bookingService.getAllMemberBooking(id);
            return View(memberBooking);
        }
        public IActionResult Create(int id)
        {
            loadMember(id);

            return View();
        }

        [HttpPost]
        public IActionResult Create( CreateBooking input , int id)
        {

          
            if (!ModelState.IsValid)
            {

                loadMember(id);
                return View(nameof(Create), input);
            }

            bool result = bookingService.CreateBooking(input);


            if (result)
                TempData["MassageSuccess"] = "Booking Created Successfully";
            else
                TempData["MassageError"] = "Booking Creation Failed";

            return RedirectToAction(nameof(Index));


        }

        public IActionResult Cancel(int memberId , int sessionId)
        {
            var cancel = bookingService.CancelBooking(memberId, sessionId);

            if (cancel)
                TempData["MassageSuccess"] = "Booking Created Successfully";
            else
                TempData["MassageError"] = "Booking Creation Failed";

            return RedirectToAction(nameof(Index));
        }



        #region HelperMethod
        private bool loadMember(int id)
        {
            var member = bookingService.getAllMemberForSelect(id);

            if (member is null && !member!.Any())
                return false;

            ViewBag.member = new SelectList(member, "Id", "Name");
            return true;
        }
        #endregion 
    }
}
