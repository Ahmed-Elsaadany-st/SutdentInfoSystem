using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(100)]
        public string? OfficeLocation { get; set; }
        #region Relation between Student and department(1=>m)
        public ICollection<Student> students { get; set; }
        #endregion
        #region Working Relationship between Department and Instructors(1=>M)
        public ICollection<Instructor> EmpInstructors { get; set; }
        #endregion
        #region Management Relationship The Department is Managed by one instructor
        public int HeadOfDepartmentId { get; set; }
        [ForeignKey(nameof(HeadOfDepartmentId))]
        public Instructor HeadOfDepartment { get; set; }

        #endregion
        #region Relation between Department and course(1=>M)
        public ICollection<Course> courses { get; set; }
        #endregion


    }
}
