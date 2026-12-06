using BookStore.Data;
using BookStore.DTOs.Author;
using BookStore.Entities;
using BookStore.FIlters;
using BookStore.Repositories.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories.AuthorRepository
{
    public class AuthorRepo : GenericRepository<Author, AuthorFilter>, IAuthorRepo
    {
        public AuthorRepo(AppDbContext db) : base(db)
        {
        }

        public async Task<bool> UpdateAsync(UpdateAuthorDto author)
        {
            var existingAuthor = await base.GetByIdAsync(author.Id);

            if (existingAuthor is null)
            {
                return false;
            }

            if (existingAuthor.Name.ToLower().Trim() != author.Name.ToLower().Trim())
            {
                existingAuthor.Name = author.Name;
                existingAuthor.ModifyDate = DateTime.UtcNow;
                await base.SaveChangesAsync();
            }

            return true;
        }

        public async Task<bool> DublicateName(string name)
        {
            return await _db.Authors
                .AnyAsync(x => x.Name == name);
        }
    }
}