using BookStore.DTOs.Book;
using BookStore.FIlters;
using BookStore.Models;
using BookStore.Repositories.BookRepo;

namespace BookStore.Services.BookService
{
    public class BookService : IBookService

    {
        private readonly IBookRepo _repo;

        public BookService(IBookRepo repo)
        {
            _repo = repo;
        }

        public Task<Response<BookDto>> Add(CreateBookDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Response<List<BookDto>>> GetAll(BookFilter filter)
        {
            throw new NotImplementedException();
        }

        public Task<Response<BookDto>> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Response<bool>> Update(UpdateBookDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
