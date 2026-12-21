using BookStore.Entities;
using BookStore.Models;
using System.Xml.Linq;

namespace BookStore.Filters
{
    public class AuthorPublisherFilter : BaseFilter<AuthorPublisher>
    {
        public override async Task<(IQueryable<AuthorPublisher>, PageInfo)> Apply(IQueryable<AuthorPublisher> query)
        {
            query = base.BaseFilterApply(query);

            return await GetFilterQueryWithPageInfo(query);
        }
    }
}
