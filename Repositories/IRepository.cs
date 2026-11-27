namespace Internet_Programciligi.Repositories
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();
        T? GetById(int id);
        void Add(T e);
        void Update(T e);
        void Delete(T e);
        void Save();
    }
}
