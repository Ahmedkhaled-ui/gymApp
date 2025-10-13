using gymManamentDAL.Data.Context;
using gymManamentDAL.Entites;
using gymManamentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymManamentDAL.Repositories.Classes
{
    public class UnitOfWork : IunitOfWork
    {
        private readonly GymDbContext dbContext;
        private readonly Dictionary<string, object> repositories = [];

        public UnitOfWork(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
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
