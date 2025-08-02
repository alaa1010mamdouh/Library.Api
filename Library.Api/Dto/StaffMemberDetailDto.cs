namespace Library.Api.Dto
{
    public class StaffMemberDetailDto
    {
        public int StaffId { get; set; }

        /// <example>أحمد محمد</example>
        public string FullName { get; set; }

        /// <example>أمين المكتبة</example>
        public string Position { get; set; }

        /// <example>ahmed@library.com</example>
        public string Email { get; set; }

        /// <example>2020-01-15</example>
        public DateTime HireDate { get; set; }

        /// <example>3 سنوات</example>
        public string Experience =>
            $"{(DateTime.Now - HireDate).TotalDays / 365:0} سنوات";
    }
}
