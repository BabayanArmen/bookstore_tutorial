using BookStore.DTOs.Publisher;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Repositories.GenericRepository;

namespace BookStore.Repositories.PublisherRepository;

public interface IPublisherRepo : IGenericRepository<Publisher, PublisherFilter>
{
    Task<bool> UpdateAsync(UpdatePublisherDto book);
    Task<bool> DublicateTitle(string title);
}