namespace BookStore.DTOs.Publisher
{
    public class UpdatePublisherDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public List<int>? AuthorIds { get; set; }
    }
}
