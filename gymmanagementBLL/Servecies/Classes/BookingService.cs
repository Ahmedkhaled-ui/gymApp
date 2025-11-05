using AutoMapper;
using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Classes;
using gymManamentDAL.Repositories.Interfaces;

namespace gymmanagementBLL.Servecies.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;

        public BookingService(IunitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CancelBooking(int memberId, int sessionID)
        {
            var member = unitOfWork.GetRepository<MemberShip>().GetById(memberId);
            if (member is null)
            
                return false;

            var session = unitOfWork.SessionRepository.GetById(sessionID);
            if (session is null)
                return false;

            var Booking = unitOfWork.BookingRepository.GetAll(X => X.SessionId == sessionID && X.MemberId == memberId)
                                                                   .FirstOrDefault(); ;
            if (Booking is null)
            
                return false;
          
                unitOfWork.GetRepository<Booking>().Delete(Booking);
            return unitOfWork.saveChanges() > 0;

            
                


        }

        public bool CreateBooking(CreateBooking createBooking)
        {
            var session = unitOfWork.SessionRepository.GetById(createBooking.SessionId);
         if (session == null) 
                return false;

         var member = unitOfWork.GetRepository<MemberShip>().GetAll(x=>x.MemberId == createBooking.MemberId).FirstOrDefault();
            if (member == null) return false;

            var NewBooking = new Booking
            {

                MemberId = createBooking.MemberId,
                createdAt = DateTime.Now,
                SessionId = createBooking.SessionId,
                
            };

            unitOfWork.GetRepository<Booking>().Add(NewBooking);
            return unitOfWork.saveChanges()>0;
        

        }

        public IEnumerable<BooKingViewModel> getAllMemberBooking(int sessionId)
        {
            var memberBooking = unitOfWork.BookingRepository.GetBySessionId(sessionId);
            return memberBooking.Select(X => new BooKingViewModel
            {
                MemberId = X.MemberId,
                SessionId = sessionId,
                MemberName = X.Member.Name,
                StarDate = X.createdAt,
                SessionStarDate = X.Session.startDate,
                SessionEnddate=X.Session.endDate,

                

            });
        }

        public IEnumerable<GetMembersForSelect> getAllMemberForSelect(int sessionId)
        {



            //var bookingMemberId= unitOfWork.GetRepository<Booking>().GetAll(x=>x.SessionId == sessionId)
            //    .Select(x=>x.MemberId).ToList();



            var member = unitOfWork.GetRepository<Member>().GetAll();

            if (member == null && !member!.Any())
                return [];
            var members = member!.Select(x => new GetMembersForSelect
            {

                Id = x.Id,
                Name = x.Name
            });

            return members;

        }

        public IEnumerable<SessionViewModel> getAllSessions()
        {
            var sessions = unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory();

            if (sessions == null || !sessions.Any())
            {
                return [];
            }
            else
            {
                var sessionMapper = mapper.Map<IEnumerable<Sessions>, IEnumerable<SessionViewModel>>(sessions);


                foreach (var session in sessionMapper)
                {
                    var bookedCount = unitOfWork.SessionRepository.countOfBookedSession(session.Id);

                    session.AvailableSlots = session.Capacity - bookedCount;

                }

                return sessionMapper;
            }

        }
    }
}
