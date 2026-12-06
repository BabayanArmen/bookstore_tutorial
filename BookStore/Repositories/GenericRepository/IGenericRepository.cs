using BookStore.Entities;
using BookStore.Filters;
using BookStore.Models;

namespace BookStore.Repositories.GenericRepository
{
    public interface IGenericRepository<TEntity, TFilter> 
        where TEntity : BaseEntity
        where TFilter : BaseFilter<TEntity>
    {
        public Task<PageResult<TEntity>> GetAllAsync(
            TFilter filter,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? includesDelegate = null);
        public Task<TEntity?> GetByIdAsync(
            int id,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? includesDelegate = null);
        public Task<TEntity> AddAsync(TEntity entity);
        public Task<bool> DeleteAsync(int id);
        public Task SaveChangesAsync();
    }
}
