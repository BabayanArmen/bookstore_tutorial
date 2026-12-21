using BookStore.Entities;
using BookStore.Models;

namespace BookStore.Filters;

public class PublisherFilter : BaseFilter<Publisher>
{
    public string? Title { get; set; }
    public override async Task<(IQueryable<Publisher>, PageInfo)> Apply(IQueryable<Publisher> query)
    {
        query = base.BaseFilterApply(query);

        if (!string.IsNullOrWhiteSpace(Title))
        {
            query = query.Where(x => x.Title.ToLower().Trim() == Title.ToLower().Trim());
        }
        
        return await GetFilterQueryWithPageInfo(query);
    }
}