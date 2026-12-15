using Dot.Net.WebApi.Data;
using Dot.Net.WebApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dot.Net.WebApi.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T>
        where T : class
    {
        protected readonly LocalDbContext _context;

        public GenericRepository(LocalDbContext context)
        {
            _context = context;
        }

        public virtual async Task<int> AddAsync(T entity)
        {
            var entry = await _context.Set<T>().AddAsync(entity);

            await _context.SaveChangesAsync();

            var primaryKey = entry.Metadata.FindPrimaryKey();

            if (primaryKey != null && primaryKey.Properties.Count > 0)
            {
                var keyName = primaryKey.Properties[0].Name;
                var property = entry.Property(keyName);

                if (property.CurrentValue != null)
                {
                    return Convert.ToInt32(property.CurrentValue);
                }
            }

            return 0;
        }

        public virtual async Task<T> GetAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);

            if (entity == null)
            {
                throw new InvalidOperationException(
                    $"The entity of type {typeof(T).Name} with ID {id} was not found.");
            }

            return entity;
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);

            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);

            if (entity == null)
            {
                return;
            }

            _context.Set<T>().Remove(entity);

            await _context.SaveChangesAsync();
        }
    }
}
