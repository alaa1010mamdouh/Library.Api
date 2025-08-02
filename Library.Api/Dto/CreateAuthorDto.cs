using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dto
{
    public class CreateAuthorDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Biography { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
    }
}
