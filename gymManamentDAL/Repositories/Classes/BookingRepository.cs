using gymManamentDAL.Data.Context;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymManamentDAL.Repositories.Classes
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private readonly GymDbContext dbContext;

        public BookingRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public IEnumerable<Booking> GetBySessionId(int sessionId)
        {
            return dbContext.Bookings.Include(x => x.Member).Include(x => x.Session)
                 .Where(x => x.SessionId == sessionId).ToList();   
                
                
                }
    }
}
