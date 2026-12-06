using BookStore.Data;
using BookStore.DTOs.Publisher;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Repositories.GenericRepository;

namespace BookStore.Repositories.PublisherRepository;

public class PublisherRepo : GenericRepository<Publisher, PublisherFilter> , IPublisherRepo
{
    public PublisherRepo(AppDbContext db) : base(db)
    {
        
    }

    public Task<bool> UpdateAsync(UpdatePublisherDto book)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DublicateTitle(string title)
    {
        throw new NotImplementedException();
    }
}
