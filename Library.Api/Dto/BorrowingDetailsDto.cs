namespace Library.Api.Dto
{
    public class BorrowingDetailsDto: BorrowingDto
    {
        public BookCopyDto BookCopy { get; set; }

        /// <summary>
        /// بيانات العضو
        /// </summary>
        public UserDto User { get; set; }
    }
}
