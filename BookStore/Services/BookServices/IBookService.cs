using BookStore.DTOs.Author;
using BookStore.DTOs.Book;
using BookStore.Filters;
using BookStore.Models;

namespace BookStore.Services.BookServices
{
    public interface IBookService
    {
        Task<Response<List<BookDto>>> GetAll(BookFilter filter);
        Task<Response<BookDto>> GetById(int id);
        Task<Response<BookDto>> Add(CreateBookDto dto);
        Task<Response<bool>> Update(UpdateBookDto dto);
        Task<Response<bool>> Delete(int id);
    }
}
