using AutoMapper;
using gymmanagementBLL.Servecies.interfaces;
using gymmanagementBLL.VeiwModels;
using gymmanagementBLL.VeiwModels.sessionViewModels;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;

namespace gymmanagementBLL.Servecies.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionService(IunitOfWork unitOfWork , IMapper mapper )
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CreatSessions(creatSessionViewModel creatSessionViewModel)
        {
            try {           
                if (!isTrainerExist(creatSessionViewModel.TrainerId))
                    return false;
                if (!isCategoryExist(creatSessionViewModel.CategoryId))
                    return false;
                if (!isvaildDateRange(creatSessionViewModel.StartDate, creatSessionViewModel.EndDate))
                    return false;
                var session = mapper.Map<creatSessionViewModel, Sessions>(creatSessionViewModel);
                unitOfWork.GetRepository<Sessions>().Add(session);
             return   unitOfWork.saveChanges()>0;
                

            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<SessionViewModel> GetAllSession()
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

        public UpdateSessionsVeiwModel GetSesionForUpdate(int sessionId)
        {
            var session = unitOfWork.GetRepository<Sessions>().GetById(sessionId);


            if (session is null)
                return null!;
            var updatedSession = mapper.Map<UpdateSessionsVeiwModel>(session);
            return updatedSession;

        }
        public bool UpdateSession(UpdateSessionsVeiwModel updateSessionsVeiwModel, int SessionID)
        {
            var session = unitOfWork.GetRepository<Sessions>().GetById(SessionID);


            if (session is null)
                return false;
            if (!isTrainerExist(updateSessionsVeiwModel.TrainerId))
                return false;
            if (!isvaildDateRange(updateSessionsVeiwModel.StartDate, updateSessionsVeiwModel.EndDate))
                return false;
            if (!CheckForUpdateSession(session))
                return false;

            session.TrainerId = updateSessionsVeiwModel.TrainerId;
            session.startDate = updateSessionsVeiwModel.StartDate;
            session.Description = updateSessionsVeiwModel.Description;
            session.updatedAt = DateTime.Now;

            session.endDate = updateSessionsVeiwModel.EndDate;


            unitOfWork.GetRepository<Sessions>().Update(session);
            return unitOfWork.saveChanges() > 0;

        }

        public SessionViewModel GetSessionById(int id)
        {
            var session = unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(id);
            if (session is null)
                return null!;
            var sessionMapper = mapper.Map<Sessions, SessionViewModel>(session);
            var bookedCount = unitOfWork.SessionRepository.countOfBookedSession(sessionMapper.Id);
            sessionMapper.AvailableSlots = sessionMapper.Capacity - bookedCount;
            return sessionMapper;

        }

        public bool RemoveSession(int sessionId)
        {
            var session = unitOfWork.GetRepository<Sessions>().GetById(sessionId);


            if (session is null)
                return false; 

            if (!CheckForRemoveSession(session))
                return false;

            unitOfWork.GetRepository<Sessions>().Delete(session);
            return unitOfWork.saveChanges() > 0;
        }

        public IEnumerable<TrainerSelectViewModel> GetAllTrainersForSelect()
        {
            var trainers = unitOfWork.GetRepository<Trainer>().GetAll();
            if (trainers == null || !trainers.Any())
            {
                return [];
            }
            else
            {
                var trainerMapper = mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSelectViewModel>>(trainers);
                return trainerMapper;
            }

        }

       

        public IEnumerable<CategorySelectViewModel> GetAllCategoriesForSelect()
        {
            var categories = unitOfWork.GetRepository<Category>().GetAll();
            if (categories == null || !categories.Any())
            {
                return [];
            }
            else
            {
                var categoryMapper = mapper.Map<IEnumerable<Category>, IEnumerable<CategorySelectViewModel>>(categories);
                return categoryMapper;
            }
        }

        public IEnumerable<MemberSelectViewModel> GetAllMemberForSelect()
        {
            var member = unitOfWork.GetRepository<Member>().GetAll();

            if (member is null && !member!.Any())
                return [];

            var MemberForSelect = member.Select(x => new MemberSelectViewModel
            {

                Id = x.Id,
                Name = x.Name,
                Phone = x.Phone
            });
            return MemberForSelect;
        }



     

        #region HelperMethod
        private bool isTrainerExist(int TrainerId)
        {
            var trainer = unitOfWork.GetRepository<Trainer>().GetById(TrainerId);
            return trainer is null ? false : true;
        }
        private bool isCategoryExist(int CategoryId)
        {
            var Category = unitOfWork.GetRepository<Category>().GetById(CategoryId);
            return Category is null ? false : true;
        }
        private bool isvaildDateRange(DateTime startDate , DateTime enddate)
        {
            return enddate > startDate && startDate > DateTime.Now ;

        }

    
        private bool CheckForUpdateSession(Sessions sessions) {

        

            if (sessions.endDate < DateTime.Now)
                return false;


            if (sessions.startDate <= DateTime.Now)
                return false;

            if (unitOfWork.SessionRepository.countOfBookedSession(sessions.Id) > 0)
                return false;

            return true;

        }
        private bool CheckForRemoveSession(Sessions sessions)
        {



            if (sessions.startDate > DateTime.Now)
                return false;


            if (sessions.startDate <= DateTime.Now && sessions.endDate > DateTime.Now)
                return false;

            if (unitOfWork.SessionRepository.countOfBookedSession(sessions.Id) > 0)
                return false;

            return true;

        }

     


        #endregion
    }
}
