using gymManamentDAL.Data.Context;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;

namespace gymManamentDAL.Repositories.Classes
{
    public class UnitOfWork : IunitOfWork
    {
        private readonly GymDbContext dbContext;
        private readonly Dictionary<string, object> repositories = [];
        public ISessionRepository SessionRepository { get; set; }

        public IBookingRepository BookingRepository
        {
            get;
        }

        public UnitOfWork(GymDbContext dbContext , ISessionRepository sessionRepository , IBookingRepository bookingRepository )
        {
            this.dbContext = dbContext;
            SessionRepository = sessionRepository;
            BookingRepository = bookingRepository;

        }


        public IRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
            var entityanme = typeof(TEntity).Name;

            if (repositories.TryGetValue(entityanme , out object? value))
                return (IRepository<TEntity>)value;


            var rerepository = new Repository<TEntity>(dbContext);
            repositories.Add(entityanme, rerepository);
            return rerepository;


        }

        public int saveChanges() => dbContext.SaveChanges();
       
    }
}
