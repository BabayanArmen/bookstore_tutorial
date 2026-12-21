using BookStore.Data;
using BookStore.Entities;
using BookStore.Filters;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Repositories.AuthorPublisherRepository
{
    public class AuthorPublisherRepo(AppDbContext _db) : IAuthorPublisherRepo
    {
        public async Task<bool> AddAsync(int authorId, int publisherId)
        {
            bool isExists = await _db.AuthorPublishers
                .AnyAsync(x => x.AuthorId == authorId && x.PublisherId == publisherId);

            if (isExists )
            {
                return false;
            }

            var authorPublisher = new AuthorPublisher
            {
                AuthorId = authorId,
                PublisherId = publisherId
            };

            _db.AuthorPublishers.Add(authorPublisher);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveAsync(int authorId, int publisherId)
        {
            var authorPublisher = await _db.AuthorPublishers
                .FirstOrDefaultAsync(x => x.AuthorId == authorId && x.PublisherId == publisherId);

            if (authorPublisher == null)
            {
                return false;
            }

            _db.AuthorPublishers.Remove(authorPublisher);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<PageResult<Author>?> GetAuthorsByPublisherId(int publisherId, AuthorPublisherFilter filter)
        {
            var query = _db.AuthorPublishers.Where(x => x.PublisherId == publisherId);
            var (filteredQuery, pageInfo) = await filter.Apply(query);

            var data = await filteredQuery
                .Select(x => x.Author)
                .ToListAsync();

            return new PageResult<Author>
            {
                Data = data,
                PageInfo = pageInfo,
            };
        }

        public async Task<PageResult<Publisher>?> GetPublishersByAuthorId(int authorId, AuthorPublisherFilter filter)
        {
            var query = _db.AuthorPublishers.Where(x => x.AuthorId == authorId);
            var (filteredQuery, pageInfo) = await filter.Apply(query);

            var data = await filteredQuery
                .Select(x => x.Publisher)
                .ToListAsync();

            return new PageResult<Publisher>
            {
                Data = data,
                PageInfo = pageInfo,
            };
        }

        public async Task<bool> AddAuthorsToPublisher(List<int> authorIds, int publisherId)
        {
            var distinctAuthorIds = authorIds.Distinct().ToList();

            var existingAuthorsWithDeleted = await _db.AuthorPublishers
                .IgnoreQueryFilters()
                .Where(x => x.PublisherId == publisherId && distinctAuthorIds.Contains(x.AuthorId))
                .ToListAsync();

            var deletedItems = existingAuthorsWithDeleted
                .Where(x => x.IsDeleted == true)
                .ToList();

            foreach (var item in deletedItems)
            {
                item.IsDeleted = false;
            }

            var existingAuthors = existingAuthorsWithDeleted
                .Select(x => x.AuthorId)
                .ToList();

            var newAuthorIds = distinctAuthorIds
                .Except(existingAuthors)
                .ToList();

            if (newAuthorIds.Count == 0 && deletedItems.Count ==0)
            {
                return false;
            }

            var items = newAuthorIds.Select(authorId =>
                    new AuthorPublisher
                    {
                        AuthorId = authorId,
                        PublisherId = publisherId
                    });

            _db.AuthorPublishers.AddRange(items);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddPublishersToAuthor(List<int> publisherIds, int authorId)
        {
            var distinctPublisherIds = publisherIds.Distinct().ToList();

            var existingPublishersWithDeleted = await _db.AuthorPublishers
                .IgnoreQueryFilters()
                .Where(x => x.AuthorId == authorId &&
                            distinctPublisherIds.Contains(x.PublisherId))
                .ToListAsync();

            var deletedItems = existingPublishersWithDeleted
                .Where(x => x.IsDeleted == true)
                .ToList();

            foreach (var item in deletedItems)
            {
                item.IsDeleted = false;
            }

            var existingPublishers = existingPublishersWithDeleted
                .Select(x => x.PublisherId)
                .ToList();

            var newPublisherIds = distinctPublisherIds
                .Except(existingPublishers)
                .ToList();

            if (newPublisherIds.Count == 0 && deletedItems.Count == 0)
            {
                return false;
            }

            var items = newPublisherIds.Select(publisherId =>
                new AuthorPublisher
                {
                    AuthorId = authorId,
                    PublisherId = publisherId
                });

            _db.AuthorPublishers.AddRange(items);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveAuthorsFromPublisher(List<int> authorIds, int publisherId)
        {
            var items = await _db.AuthorPublishers
                .Where(x => x.PublisherId == publisherId && authorIds.Contains(x.AuthorId))
                .ToListAsync();

            if (items.Count == 0)
            {
                return false;
            }

            _db.AuthorPublishers.RemoveRange(items);

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemovePublishersFromAuthor(List<int> publisherIds, int authorId)
        {
            var items = await _db.AuthorPublishers
                .Where(x => x.AuthorId == authorId && publisherIds.Contains(x.PublisherId))
                .ToListAsync();

            if (items.Count == 0)
            {
                return false;
            }

            _db.AuthorPublishers.RemoveRange(items);

            await _db.SaveChangesAsync();

            return true;
        }
    }
}
