using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        #region Working Relationship between Department and Instructors(1=>M)
        public int WorkingDepartmentId { get; set; }

        [ForeignKey(nameof(WorkingDepartmentId))]
        public Department WorkingDepartment { get; set; }
        #endregion
        #region Management Relationship
        public Department ManagedDepartment { get; set; }
        #endregion
        #region Relation With CourseSchedules
        public ICollection<CourseSchedules> courseSchedules { get; set; }
        #endregion
    }
}
