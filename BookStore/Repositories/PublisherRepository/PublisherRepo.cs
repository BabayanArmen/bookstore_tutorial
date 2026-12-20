using BookStore.Data;
using BookStore.DTOs.Publisher;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Repositories.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories.PublisherRepository;

public class PublisherRepo : GenericRepository<Publisher, PublisherFilter> , IPublisherRepo
{
    public PublisherRepo(AppDbContext db) : base(db)
    {
    }

    public async Task<bool> UpdateAsync(UpdatePublisherDto dto)
    {
        var existingPublisher = await base.GetByIdAsync(dto.Id);

        if (existingPublisher is null)
        {
            return false;
        }

        bool changes = false;

        if (existingPublisher.Title.ToLower().Trim() != dto.Title.ToLower().Trim())
        {
            existingPublisher.Title = dto.Title;
            changes = true;
        }

        // TODO implement update
        //if (dto.)

        if (changes)
        {
            await base.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DublicateTitle(string title)
    {
        return await _db.Publishers
            .AnyAsync(x  => x.Title == title);
    }
}
