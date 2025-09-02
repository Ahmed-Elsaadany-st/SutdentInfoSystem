using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Student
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
        [Phone]
        public string? Phone { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }
        #region Relation between Student and department(1=>m)
        public int DepratmentId { get; set; }
        [ForeignKey(nameof(Department))]
        public Department department { get; set; }
        #endregion
        #region M-N relation between Sutdents and Courses
        public ICollection<Enrollment> Enrollments { get; set; }
        #endregion
        #region M-N Relation Student - Assignments
        public ICollection<Submissions> submissions { get; set; }
        #endregion
        #region 1-M Relation with ExamResult
        public ICollection<ExamResults> examResults { get; set; }
        #endregion
        #region Loans Relationship
        public ICollection<BookLoans> BookLoans { get; set; }
        #endregion

    }
}
