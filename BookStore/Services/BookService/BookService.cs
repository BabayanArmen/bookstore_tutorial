using BookStore.DTOs.Author;
using BookStore.DTOs.Book;
using BookStore.Entities;
using BookStore.FIlters;
using BookStore.Mappers;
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

        public async Task<Response<BookDto>> Add(CreateBookDto dto)
        {
            var dublicate = await _repo.DublicateTitle(dto.Title);

            if (dublicate)
            {
                return Result.Fail<BookDto>("Title is already exists");
            }

            var book = await _repo.AddAsync(dto.CreateToEntity());

            if (book is null)
            {
                return Result.Fail<BookDto>("Not created");
            }

            return Result.Success<BookDto>(book.ToDto());
        }

        public async Task<Response<bool>> Delete(int id)
        {
            var result = await _repo.DeleteAsync(id);

            if (!result)
            {
                return Result.Fail<bool>("Book not found");
            }

            return Result.Success<bool>(result);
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
