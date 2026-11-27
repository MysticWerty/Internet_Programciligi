using Internet_Programciligi.Data;

namespace Internet_Programciligi.Repositories
{
    public class Repository<T>(ApplicationDbContext context) : IRepository<T> where T : class
    {
        public IQueryable<T> Query() => context.Set<T>();

        public T? GetById(int id) => context.Set<T>().Find(id);

        public void Add(T e) => context.Set<T>().Add(e);

        public void Update(T e) => context.Set<T>().Update(e);

        public void Delete(T e) => context.Set<T>().Remove(e);

        public void Save() => context.SaveChanges();
    }
}
