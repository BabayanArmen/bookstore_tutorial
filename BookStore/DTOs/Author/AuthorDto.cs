using BookStore.DTOs.Book;
using BookStore.DTOs.Publisher;
using System.Text.Json.Serialization;

namespace BookStore.DTOs.Author
{
    public class AuthorDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public List<int>? BookIds { get; set; }
        public List<BookDto>? Books { get; set; }
        public List<int>? PublisherIds { get; set; }

        public List<PublisherDto>? Publishers { get; set; }
    }
}
