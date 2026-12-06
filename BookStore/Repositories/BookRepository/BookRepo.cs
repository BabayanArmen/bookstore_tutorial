using BookStore.Data;
using BookStore.DTOs.Book;
using BookStore.Entities;
using BookStore.FIlters;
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

            bool hasChanges = false;

            if (existingBook.Title.ToLower().Trim() != book.Title.ToLower().Trim())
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
                existingBook.ModifyDate = book.ModifyDate;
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
