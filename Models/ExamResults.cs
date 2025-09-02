using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class ExamResults
    {
        [Key]
        public int ExamResultId { get; set; }

        #region 1-1 Relationship with Exam
        public int ExamId { get; set; }

        [ForeignKey(nameof(ExamId))]
        public Exam Exam { get; set; }
        #endregion

        #region 1-1 Relationship with Student
        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; } 
        #endregion

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Score { get; set; }
    }
}
