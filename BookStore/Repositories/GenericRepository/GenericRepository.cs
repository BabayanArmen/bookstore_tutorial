using BookStore.Data;
using BookStore.Entities;
using BookStore.FIlters;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories.GenericRepository
{
    public class GenericRepository<TEntity, TUpdateEntity, TFilter> 
        : IGenericRepository<TEntity, TUpdateEntity, TFilter>
        where TEntity : BaseEntity
        where TFilter : BaseFilter<TEntity>
    {
        protected readonly AppDbContext _db;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(AppDbContext db)
        {
            _db = db;
            _dbSet = db.Set<TEntity>();
        }

        public async Task<PageResult<TEntity>> GetAllAsync(TFilter filter, Func<IQueryable<TEntity>, IQueryable<TEntity>>? includesDelegate = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (includesDelegate != null)
            {
                query = includesDelegate(query);
            }

            var (filteredQuery, pageInfo) = filter.Apply(query);

            var data = await filteredQuery.ToListAsync();

            return new PageResult<TEntity>
            {
                Data = data,
                PageInfo = pageInfo,
            };
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public Task<bool> UpdateAsync(TUpdateEntity entity)
        {
    //        var existingAuthor = await _db.Authors
    //.FirstOrDefaultAsync(x => x.Id == author.Id);

    //        if (existingAuthor is null)
    //        {
    //            return false;
    //        }

    //        existingAuthor.Name = author.Name;
    //        existingAuthor.ModifyDate = DateTime.UtcNow;

    //        await _db.SaveChangesAsync();

    //        return true;
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbSet
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                return false;
            }

            entity.IsDeleted = true;
            entity.ModifyDate = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return true;
        }
    }
}
