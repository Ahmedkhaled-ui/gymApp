using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;

namespace gymmanagementBLL.Servecies.Classes
{
    public class AnaliyticsService : IAnaliytics
    {
        private readonly IunitOfWork unitOfWork;

        public AnaliyticsService(IunitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public AnaliyticsVeiwModel GetAnaliyticsData()
        {

            return new AnaliyticsVeiwModel
            {
                ActiveMembers = unitOfWork.GetRepository<MemberShip>().GetAll(m => m.stutes == "Active").Count(),
                TotalMembers = unitOfWork.GetRepository<Member>().GetAll().Count(),
                Trainers = unitOfWork.GetRepository<Trainer>().GetAll().Count(),
                UpcomingSessions = unitOfWork.GetRepository<Sessions>().GetAll(s => s.startDate > DateTime.Now).Count(),
                OngoingSessions = unitOfWork.GetRepository<Sessions>().GetAll(s => s.startDate <= DateTime.Now && s.endDate >= DateTime.Now).Count(),
                CompletedSessions = unitOfWork.GetRepository<Sessions>().GetAll(s => s.endDate < DateTime.Now).Count()
            }            
                     
              ;
        }
    }
}
