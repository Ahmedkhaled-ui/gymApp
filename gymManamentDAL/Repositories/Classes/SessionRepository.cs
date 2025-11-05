using gymManamentDAL.Data.Context;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace gymManamentDAL.Repositories.Classes
{
    public class SessionRepository : Repository<Sessions>, ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public int countOfBookedSession(int sessionId)
        {

            return dbContext.Bookings.Where(x=>x.SessionId == sessionId).Count();
        }

        public IEnumerable<Sessions> GetAllSessionWithTrainerAndCategory()
        {
            return dbContext.Sessions
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .ToList();
        }


        //public IEnumerable<Sessions> GetAllSessionBooking()
        //{
        //    return dbContext.Sessions
        //        .Include(s => s.Bookings)
        //        .ToList();
        //}

        public Sessions GetSessionWithTrainerAndCategory(int sessionId)
        {
            return dbContext.Sessions
                          .Include(s => s.Trainer)
                          .Include(s => s.Category)
                          .FirstOrDefault(x=>x.Id == sessionId)!;
        }
    }
}
