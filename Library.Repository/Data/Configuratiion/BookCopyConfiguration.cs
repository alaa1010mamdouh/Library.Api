using Library.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.Data.Configuratiion
{
    public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
    {
        public void Configure(EntityTypeBuilder<BookCopy> builder)
        {
            builder.HasKey(bc => bc.Id);

            builder.Property(bc => bc.Barcode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(bc => bc.Status)
                .HasConversion<int>();

            builder.HasOne(bc => bc.Book)
                .WithMany(b => b.Copies)
                .HasForeignKey(bc => bc.BookId)
                .OnDelete(DeleteBehavior.Restrict);

           

            builder.HasIndex(bc => bc.Barcode)
                .IsUnique();

            builder.HasIndex(bc => bc.Status);
        }
    }
}
