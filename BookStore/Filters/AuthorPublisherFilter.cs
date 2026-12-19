using BookStore.Entities;
using BookStore.Models;
using System.Xml.Linq;

namespace BookStore.Filters
{
    public class AuthorPublisherFilter : BaseFilter<AuthorPublisher>
    {
        public override (IQueryable<AuthorPublisher>, PageInfo) Apply(IQueryable<AuthorPublisher> query)
        {
            query = base.BaseFilterApply(query);

            return GetFilterQueryWithPageInfo(query);
        }
    }
}
