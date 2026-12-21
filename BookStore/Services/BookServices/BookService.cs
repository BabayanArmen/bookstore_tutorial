using BookStore.DTOs.Book;
using BookStore.Filters;
using BookStore.Mappers;
using BookStore.Models;
using BookStore.Repositories.BookRepository;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Services.BookServices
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
            //// TODO add book.AuthorId existence
            
            var dublicate = await _repo.DublicateTitle(dto.Title, null);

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

        public async Task<Response<List<BookDto>>> GetAll(BookFilter filter)
        {
            var result = await _repo.GetAllAsync
                (
                    filter,
                    query => query.Include(x => x.Author)
                );

            if (result is null)
            {
                return Result.Fail<List<BookDto>>("Result not found");
            }

            return Result.Success<List<BookDto>>
            (
                result?.Data?.Select(x => x.ToDto()).ToList(),
                result?.PageInfo
            );
        }

        public async Task<Response<BookDto>> GetById(int id)
        {
            var book = await _repo.GetByIdAsync
                (
                    id,
                    query => query.Include(x => x.Author)
                );

            if (book is null)
            {
                return Result.Fail<BookDto>("Result not found");
            }

            return Result.Success<BookDto>(book.ToDto());
        }

        public async Task<Response<bool>> Update(UpdateBookDto dto)
        {
            var dublicate = await _repo.DublicateTitle(dto.Title, dto.Id);

            if (dublicate)
            {
                return Result.Fail<bool>("Title is already exists");
            }

            var result = await _repo.UpdateAsync(dto);

            if (!result)
            {
                return Result.Fail<bool>("Book not found");
            }

            return Result.Success<bool>(result);
        }
    }
}
