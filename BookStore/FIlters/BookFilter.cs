using BookStore.Entities;
using BookStore.Models;
using System.Xml.Linq;

namespace BookStore.FIlters
{
    public class BookFilter : BaseFilter<Book>
    {
        public string? Title { get; set; }

        public override (IQueryable<Book>, PageInfo) Apply(IQueryable<Book> query)
        {
            query = base.BaseFilterApply(query);

            if (!string.IsNullOrWhiteSpace(Title))
            {
                query = query.Where(x => x.Title.ToLower().Contains(Title.ToLower()));
            }

            return GetFilterQueryWithPageInfo(query);
        }
    }
}
