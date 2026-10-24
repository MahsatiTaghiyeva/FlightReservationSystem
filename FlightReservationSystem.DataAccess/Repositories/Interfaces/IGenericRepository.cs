    // AddAsync()
    // GetByIdAsync()
    // GetAllAsync()
    // UpdateAsync()
    // DeleteAsync()
    // SaveChangesAsync()
public interface IGenericRepository<T> where T : class
{
    Task AddAsync(T entity);
    Task<T?> GetByIdAsync(int id);
    Task<IQueryable<T>> GetAllAsync();
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task SaveChangesAsync();
}