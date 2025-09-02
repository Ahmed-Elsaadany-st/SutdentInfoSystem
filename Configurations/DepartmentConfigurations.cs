using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SutdentInfoSystem.Models;

namespace SutdentInfoSystem.Configurations
{
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {

            #region Working Relationship
            builder.HasMany(d => d.EmpInstructors)
                .WithOne(i => i.WorkingDepartment)
                .HasForeignKey(i => i.WorkingDepartmentId)
                .OnDelete(deleteBehavior: DeleteBehavior.NoAction);

            #endregion
            #region Management Relationship
            builder.HasOne(d => d.HeadOfDepartment)
                .WithOne(i => i.ManagedDepartment)
                .HasForeignKey<Department>(d => d.HeadOfDepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
