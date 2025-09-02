using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Credits must be greater than 0")]
        public int Credits { get; set; }

        #region Relation between Department and courses(1=>M)
        public int DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public Department AssignedDepartment { get; set; }
        #endregion
        #region M-N relation between Sutdents and Courses
        public ICollection<Enrollment>Enrollments { get; set; }
        #endregion
        #region Relation With CourseSchedules
        public ICollection<CourseSchedules> courseSchedules { get; set;}
        #endregion
        #region Relation with Assignments (1-M)
        public ICollection<Assignment> assignments { get; set; }
        #endregion
        #region relation with Exam 
        public ICollection<Exam>exams { get; set; }
        #endregion
    }
}
