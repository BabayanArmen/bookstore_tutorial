using BookStore.Entities;
using BookStore.Models;

namespace BookStore.FIlters
{
    public abstract class BaseFilter<T> where T : BaseEntity
    {
        public int? Id { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }
        public bool? IsDeleted { get; set; }

        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;

        public IQueryable<T> BaseFilterApply(IQueryable<T> query)
        {
            if (Id.HasValue)
            {
                query = query.Where(x => x.Id == Id);
            }

            if (CreateDate.HasValue)
            {
                query = query.Where(x => x.CreateDate == CreateDate);
            }

            if (ModifyDate.HasValue)
            {
                query = query.Where(x => x.ModifyDate.HasValue && x.ModifyDate == ModifyDate);
            }

            if (IsDeleted.HasValue)
            {
                query = query.Where(x => x.IsDeleted == IsDeleted.Value);
            }
            else
            {
                query = query.Where(x => !x.IsDeleted);
            }

            return query;
        }

        public (IQueryable<T>, PageInfo) GetFilterQueryWithPageInfo(IQueryable<T> query)
        {
            var totalRecords = query.Count();

            var pageSize = Math.Clamp(Take, 1, 100);

            var pageNumber = Math.Max(Skip, 1);

            var filteredQuery = query
                  .OrderBy(x => x.Id)
                  .Skip((pageNumber - 1) * pageSize)
                  .Take(pageSize);

            var pageInfo = new PageInfo
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };

            return (filteredQuery, pageInfo);
        }

        public abstract (IQueryable<T>, PageInfo) Apply(IQueryable<T> query);

    }
}
