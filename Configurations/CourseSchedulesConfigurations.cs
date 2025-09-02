using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutdentInfoSystem.Models;

namespace SutdentInfoSystem.Configurations
{
    public class CourseSchedulesConfigurations : IEntityTypeConfiguration<CourseSchedules>
    {
        public void Configure(EntityTypeBuilder<CourseSchedules> builder)
        {
            builder.HasOne(cs=>cs.ClassRoom)
                .WithMany(cr=>cr.courseSchedules)
                .HasForeignKey(cs=>cs.ClassRoomId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(cs=>cs.TeachingInstructor)
                .WithMany(ti=>ti.courseSchedules)
                .HasForeignKey(cs=>cs.TeachingInstructorId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(cs=>cs.TeachedCourse)
                .WithMany(tc=>tc.courseSchedules)
                .HasForeignKey(cs=>cs.TeachedCourseId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
