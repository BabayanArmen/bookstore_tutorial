using BookStore.DTOs.Author;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Models;
using BookStore.Repositories.GenericRepository;

namespace BookStore.Repositories.AuthorRepository
{
    public interface IAuthorRepo : IGenericRepository<Author, AuthorFilter>
    {
        Task<bool> UpdateAsync(UpdateAuthorDto author);
        Task<bool> DublicateName(string name);
    }
}
