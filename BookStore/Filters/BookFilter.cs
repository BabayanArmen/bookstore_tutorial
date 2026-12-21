using BookStore.Entities;
using BookStore.Models;
using System.Xml.Linq;

namespace BookStore.Filters
{
    public class BookFilter : BaseFilter<Book>
    {
        public string? Title { get; set; }

        public override async Task<(IQueryable<Book>, PageInfo)> Apply(IQueryable<Book> query)
        {
            query = base.BaseFilterApply(query);

            if (!string.IsNullOrWhiteSpace(Title))
            {
                query = query.Where(x => x.Title.ToLower().Contains(Title.ToLower()));
            }

            return await GetFilterQueryWithPageInfo(query);
        }
    }
}
