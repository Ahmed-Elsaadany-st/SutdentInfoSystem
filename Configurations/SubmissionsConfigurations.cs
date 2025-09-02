using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutdentInfoSystem.Models;

namespace SutdentInfoSystem.Configurations
{
    public class SubmissionsConfigurations : IEntityTypeConfiguration<Submissions>
    {
        public void Configure(EntityTypeBuilder<Submissions> builder)
        {
            builder.HasOne(s=>s.Assignment)
                .WithMany()
                .HasForeignKey(s=>s.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
