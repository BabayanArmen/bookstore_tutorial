using BookStore.DTOs.Publisher;
using BookStore.Filters;
using BookStore.Models;

namespace BookStore.Services.PublisherServices
{
    public interface IPublisherService
    {
        Task<Response<List<PublisherDto>>> GetAll(PublisherFilter filter);
        Task<Response<PublisherDto>> GetById(int id);
        Task<Response<PublisherDto>> Add(CreatePublisherDto dto);
        Task<Response<bool>> Update(UpdatePublisherDto dto);
        Task<Response<bool>> Delete(int id);

        Task<Response<bool>> AddAuthors(List<int> authorIds, int publisherId);
        Task<Response<bool>> RemoveAuthors(List<int> authorIds, int publisherId);
    }
}
