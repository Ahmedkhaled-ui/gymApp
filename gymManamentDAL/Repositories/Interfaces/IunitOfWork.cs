using gymManamentDAL.Entites;

namespace gymManamentDAL.Repositories.Interfaces
{
    public interface IunitOfWork
    { 
        IRepository<TEntity>  GetRepository<TEntity> () where TEntity : BaseEntity;
        public IBookingRepository BookingRepository { get; }

        public ISessionRepository SessionRepository { get; set; }
        int saveChanges();


            }
}
