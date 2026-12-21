using BookStore.DTOs.Author;
using BookStore.DTOs.Book;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Repositories.GenericRepository;

namespace BookStore.Repositories.BookRepository
{
    public interface IBookRepo : IGenericRepository<Book, BookFilter>
    {
        Task<bool> UpdateAsync(UpdateBookDto book);
        Task<bool> DublicateTitle(string title, int? id = null);
    }
}
