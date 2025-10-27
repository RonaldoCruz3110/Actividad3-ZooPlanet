using Actividad3_ZooPlanet.Models.Entities;
using Actividad3_Zooplanet.Repositories;

namespace Actividad3_Zooplanet.Repositories
{
    public class Repository<T> where T : class
    {
        public Repository(AnimalesContext context)
        {
            Context = context;
        }

        public AnimalesContext Context { get; set; }

        public IQueryable<T> GetAll()
        {
            return Context.Set<T>(); 
        }

        public T? GetById(object id)
        {
            return Context.Find<T>(id);
        }

        public void Insert(T entity)
        {
            Context.Add(entity);
            Context.SaveChanges();
        }

        public void Update(T entity)
        {
            Context.Update(entity);
            Context.SaveChanges();
        }

        public void Delete(object id)
        {
            T? entity = GetById(id);
            if (entity != null)
            {
                Context.Remove(entity);
                Context.SaveChanges();
            }
        }
    }
}
