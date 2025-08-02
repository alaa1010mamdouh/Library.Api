using System.ComponentModel.DataAnnotations;

namespace Library.Api.Dto
{
    public class CreateBorrowingDto
    {
        [Required(ErrorMessage = "BookCopyId is required")]
        public int BookCopyId { get; set; }

        /// <summary>
        /// معرّف العضو
        /// </summary>
        /// <example>10</example>
        [Required(ErrorMessage = "UserId is required")]
        public int UserId { get; set; }
    }
}
