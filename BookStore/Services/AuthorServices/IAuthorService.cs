using BookStore.DTOs.Author;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Models;

namespace BookStore.Services.AuthorServices
{
    public interface IAuthorService
    {
        Task<Response<List<AuthorDto>>> GetAll(AuthorFilter filter);
        Task<Response<AuthorDto>> GetById(int id);
        Task<Response<AuthorDto>> Add(CreateAuthorDto dto);
        Task<Response<bool>> Update(UpdateAuthorDto dto);
        Task<Response<bool>> Delete(int id);

        Task<Response<bool>> AddPublishers(List<int> publisherId, int authorId);
        Task<Response<bool>> RemovePublishers(List<int> publisherId, int authorId);
    }
}
