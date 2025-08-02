using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dto
{
    public class UpdateAuthorDto
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        public string Biography { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
    }
}
