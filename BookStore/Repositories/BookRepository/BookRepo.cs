using BookStore.Data;
using BookStore.DTOs.Book;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Repositories.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories.BookRepository
{
    public class BookRepo : GenericRepository<Book, BookFilter>, IBookRepo
    {
        public BookRepo(AppDbContext db) : base(db)
        {

        }
        public async Task<bool> UpdateAsync(UpdateBookDto book)
        {
            var existingBook = await base.GetByIdAsync(book.Id);

            if (existingBook is null)
            {
                return false;
            }

            if (await DublicateTitle(book.Title))
            {
                return false;
            }

            bool hasChanges = false;

            if (existingBook.Title != book.Title)
            {
                existingBook.Title = book.Title;
                hasChanges = true;
            }

            if (existingBook.AuthorId != book.AuthorId)
            {
                existingBook.AuthorId = book.AuthorId;
                hasChanges = true;
            }

            if (hasChanges)
            {
                await base.SaveChangesAsync();
            }

            return true;
        }
        public async Task<bool> DublicateTitle(string title)
        {
            return await _db.Books
                .AnyAsync(x => x.Title == title);
        }

    }
}
