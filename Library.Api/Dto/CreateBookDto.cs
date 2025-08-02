using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dto
{
    public class CreateBookDto
    {
        [Required] public string Title { get; set; }
        [Required] public string ISBN { get; set; }
        [Required] public int PublishYear { get; set; }
        [Required] public int PublisherId { get; set; }
        [Required] public int CategoryId { get; set; }
        public List<int> AuthorIds { get; set; } = new();
    }
}
