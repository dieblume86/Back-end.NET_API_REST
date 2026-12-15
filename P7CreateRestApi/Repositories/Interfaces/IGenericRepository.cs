namespace Dot.Net.WebApi.Repositories.Interfaces
{
    public interface IGenericRepository<T>
        where T : class
    {
        Task<int> AddAsync(T entity);

        Task<T> GetAsync(int id);
        Task<List<T>> GetAllAsync();

        Task UpdateAsync(T entity);

        Task DeleteAsync(int id);
    }
}
