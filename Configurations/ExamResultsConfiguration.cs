using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutdentInfoSystem.Models;

namespace SutdentInfoSystem.Configurations
{
    public class ExamResultsConfiguration : IEntityTypeConfiguration<ExamResults>
    {
        public void Configure(EntityTypeBuilder<ExamResults> builder)
        {
            builder.HasOne(er => er.Student)
                .WithMany(s=>s.examResults)
                .HasForeignKey(er => er.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(er=>er.Exam)
                .WithMany(e=>e.examResults)
                .HasForeignKey(er=>er.ExamId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
