using BookStore.DTOs.Author;
using BookStore.DTOs.Book;
using BookStore.Entities;

namespace BookStore.Mappers
{
    public static class AuthorMapper
    {
        public static AuthorDto ToDto(this Author author, bool includeBook = false)
        {
            return new AuthorDto
            {
                Id = author.Id,
                CreateDate = author.CreateDate,
                ModifyDate = author.ModifyDate,
                IsDeleted = author.IsDeleted,
                Name = author.Name,

                BookIds = author.Books
                    .Select(b => b.Id)
                    .ToList(),

                Books = includeBook 
                    ? author.Books
                    .Select(b => new BookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                    }).ToList() 
                    : null,

                PublisherIds = author.AuthorPublishers
                    .Select(ap => ap.PublisherId)
                    .ToList()
            };
        }

        public static Author CreateToEntity(this CreateAuthorDto dto)
        {
            return new Author
            {
                Name = dto.Name
            };
        }
    }
}
