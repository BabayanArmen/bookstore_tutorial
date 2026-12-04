using BookStore.DTOs.Author;
using BookStore.Entities;
using BookStore.FIlters;
using BookStore.Models;
using BookStore.Repositories.GenericRepository;

namespace BookStore.Repositories.AuthorRepo
{
    //public interface IAuthorRepo
    //{
    //    Task<PageResult<Author>> GetAllAsync(AuthorFilter filter);
    //    Task<Author?> GetByIdAsync(int id);
    //    Task<Author> AddAsync(Author author);
    //    Task<bool> UpdateAsync(UpdateAuthorDto author);
    //    Task<bool> DeleteAsync(int id);
    //    Task<bool> IsNameExists(string name);
    //}

    // with generic version
    public interface IAuthorRepo : IGenericRepository<Author, AuthorFilter>
    {
        Task<bool> UpdateAsync(UpdateAuthorDto author);
        Task<bool> DublicateName(string name);
    }
}
