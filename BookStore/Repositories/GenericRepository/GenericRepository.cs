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

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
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

        public async Task<PageResult<TEntity>> GetAllAsync(TFilter filter, Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null) 
        {

            //IQueryable<TEntity> query = _dbSet;

            //if (includes != null)
            //{
            //    query = includes(query);
            //}

            //var (filteredQuery, pageInfo) = filter.Apply(query);

            //var data = await filteredQuery.ToListAsync();

            //return new PageResult<TEntity>
            //{
            //    Data = data,
            //    PageInfo = pageInfo
            //};


            //var query = _dbSet
            //    .Include(x => x.Books)
            //    .Include(x => x.AuthorPublishers)
            //    .AsQueryable();

            //var (filteredQuery, pageInfo) = filter.Apply(query);

            //var autors = await filteredQuery
            //    .ToListAsync();

            //return new PageResult<Author>
            //{
            //    Data = autors,
            //    PageInfo = pageInfo
            //};

            IQueryable<TEntity> query = _dbSet;

            if (includes != null)
            {
                query = includes(query);
            }

            var (filteredQuery, pageInfo) = filter.Apply(query);



            return null;
        }

        public Task<TEntity?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(TUpdateEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
