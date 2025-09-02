using Microsoft.EntityFrameworkCore;
using SutdentInfoSystem.Models;

namespace SutdentInfoSystem.Configurations
{
    public class BookLoansConfigurations : IEntityTypeConfiguration<BookLoans>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<BookLoans> builder)
        {
            builder.HasOne(bl=>bl.Student)
                .WithMany()
                .HasForeignKey(bl=>bl.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(bl=>bl.Book)
                .WithMany()
                .HasForeignKey(bl=>bl.BookId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
