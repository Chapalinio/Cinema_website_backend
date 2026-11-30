namespace DLL.Repositories.Interfaces;

public interface IRepository<T>
{
    Task<bool> AddAsync(T data);
    Task<bool> EditAsync(int id, T data);
    Task<bool> RemoveAsync(int id);
    Task<IEnumerable<T>?> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task SaveChangesAsync();
}
