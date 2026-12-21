using BookStore.Entities;
using BookStore.Models;

namespace BookStore.Filters
{
    public class AuthorFilter : BaseFilter<Author>
    {
        public string? Name { get; set; }

        public override async Task<(IQueryable<Author>, PageInfo)> Apply(IQueryable<Author> query)
        {
            query = base.BaseFilterApply(query);

            if (!string.IsNullOrWhiteSpace(Name))
            {
                query = query.Where(x => x.Name.ToLower().Contains(Name.ToLower()));
            }

            return await GetFilterQueryWithPageInfo(query);
        }
    }
}