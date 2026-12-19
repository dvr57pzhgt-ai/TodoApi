using TodoApi.Data;

namespace TodoApi.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(AppDbContext db) => _db = db;

    public IRepository<T> Repository<T>() where T : class
    {
        if (!_repositories.ContainsKey(typeof(T)))
            _repositories[typeof(T)] = new Repository<T>(_db);

        return (IRepository<T>)_repositories[typeof(T)];
    }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}