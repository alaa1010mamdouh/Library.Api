namespace Library.Api.Dto
{
    public class BranchWithStaffDto
    {
        public int BranchId { get; set; }

        /// <example>الفرع الرئيسي</example>
        public string BranchName { get; set; }

        /// <example>123 شارع المعرفة، الرياض</example>
        public string Address { get; set; }

        /// <example>08:00 - 20:00</example>
        public string WorkingHours { get; set; }

        /// <summary>
        /// قائمة بالموظفين في هذا الفرع
        /// </summary>
        public List<StaffMemberDetailDto> StaffMembers { get; set; } = new();

        /// <example>5</example>
        public int TotalStaffCount => StaffMembers.Count;

        /// <example>42</example>
        public int AvailableBooksCount { get; set; }
    }
}
