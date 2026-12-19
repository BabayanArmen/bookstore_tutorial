using BookStore.Entities;
using BookStore.Filters;
using BookStore.Models;

namespace BookStore.Repositories.AuthorPublisherRepository
{
    public interface IAuthorPublisherRepo
    {
        Task<bool> AddAsync(int authorId, int publisherId);
        Task<bool> AddAuthorsToPublisher(List<int> authorIds, int publisherId);
        Task<bool> AddPublishersToAuthor(List<int> publisherIds, int authorId);

        Task<bool> RemoveAsync(int authorId, int publisherId);
        Task<bool> RemoveAuthorsFromPublisher(List<int> authorIds, int publisherId);
        Task<bool> RemovePublishersFromAuthor(List<int> publisherIds, int authorId);

        Task<PageResult<Publisher>?> GetPublishersByAuthorId(int authorId, AuthorPublisherFilter filter);
        Task<PageResult<Author>?> GetAuthorsByPublisherId(int publisherId, AuthorPublisherFilter filter);
    }
}
