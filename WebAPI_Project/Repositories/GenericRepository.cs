using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _dbContext;

        public GenericRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<T> CreateAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        // Soft delete: the row stays in the database, the global query filter hides it
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null)
                return false;

            entity.IsDeleted = true;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
            => await _dbContext.Set<T>().ToListAsync();

        // FirstOrDefaultAsync (not FindAsync) so the soft-delete query filter is applied
        public async Task<T?> GetByIdAsync(int id)
            => await _dbContext.Set<T>().FirstOrDefaultAsync(e => e.Id == id);

        public async Task<bool> UpdateAsync(T entity)
        {
            var model = await GetByIdAsync(entity.Id);
            if (model is null)
                return false;

            _dbContext.Entry(model).CurrentValues.SetValues(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
