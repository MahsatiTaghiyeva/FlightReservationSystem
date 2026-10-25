namespace FlightReservationSystem.DataAccess.Repositories.Interfaces;
public interface IGenericRepository<T> where T : class
{
    Task AddAsync(T entity);

    Task<T?> GetByIdAsync(int id);

    Task<List<T>> GetAllAsync();

    Task UpdateAsync(T entity);

    Task DeleteAsync(T entity);

    Task SaveChangesAsync();

    IQueryable<T> Query();
}