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
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext dbContext;

        public Repository( GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void Add(TEntity entity)
        {

            dbContext.Set<TEntity>().Add(entity);
            dbContext.SaveChanges();

        }

        public void Delete(TEntity entity)
        {

            dbContext.Remove(entity);
            dbContext.SaveChanges();
        }

       

        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
        {
            if(condition is not null)
            return dbContext.Set<TEntity>().AsNoTracking().Where(condition).ToList();
            else
                return dbContext.Set<TEntity>().AsNoTracking().ToList();

        }

        public TEntity? GetById(int id) =>  dbContext.Set<TEntity>().Find(id);

       

        public void Update(TEntity entity)
        {
            dbContext.Update(entity);
            dbContext.SaveChanges();
        }
    }
}
