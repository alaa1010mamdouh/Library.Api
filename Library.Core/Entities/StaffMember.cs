namespace Library.Core.Entities
{
    public class StaffMember
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }

        public int LibraryBranchId { get; set; }
        public LibraryBranch LibraryBranch { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}