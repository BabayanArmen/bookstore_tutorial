using BookStore.DTOs.Author;
using BookStore.Entities;
using BookStore.FIlters;
using BookStore.Models;

namespace BookStore.Repositories.GenericRepository
{
    public interface IGenericRepository<TEntity, TUpdateEntity, TFilter> 
        where TEntity : BaseEntity
        where TFilter : BaseFilter<TEntity>
    {
        Task<PageResult<TEntity>> GetAllAsync(
            TFilter filter,
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? includesDelegate = null);
        Task<TEntity?> GetByIdAsync(int id);
        Task<TEntity> AddAsync(TEntity entity);
        Task<bool> UpdateAsync(TUpdateEntity entity);
        Task<bool> DeleteAsync(int id);
    }
}
