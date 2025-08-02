using Library.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository
{
    public class LibraryDbContext:DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());  
        }

        // DbSet properties for your entities
        public DbSet<Books> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<BookReview> BookReviews { get; set; }

        // Authors and publishers
        public DbSet<Author> Authors { get; set; }
        public DbSet<Publisher> Publishers { get; set; }

        // Categories
        public DbSet<Category> Categories { get; set; }

        // Library branches and staff
        public DbSet<LibraryBranch> LibraryBranches { get; set; }
        public DbSet<StaffMember> StaffMembers { get; set; }

        // Users and borrowing system
        public DbSet<User> Users { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        // Add other DbSet properties as needed
    }
}
