using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dto
{
    public class CreateLibraryBranchDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        public string Phone { get; set; }

        [Required]
        public TimeSpan OpenTime { get; set; }

        [Required]
        public TimeSpan CloseTime { get; set; }
    }
}
