using gymManamentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymManamentDAL.Repositories.Interfaces
{
    public interface IunitOfWork
    { 
        IRepository<TEntity>  GetRepository<TEntity> () where TEntity : BaseEntity;

        int saveChanges();


            }
}
