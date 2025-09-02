using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Submissions
    {
        [Key]
        public int SubmissionId { get; set; }

        #region Relationship with Assignment
        public int AssignmentId { get; set; }

        [ForeignKey(nameof(AssignmentId))]
        public Assignment Assignment { get; set; }
        #endregion

        #region Relationship with Student
        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; } 
        #endregion

        [Required]
        public DateTime SubmissionDate { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Grade { get; set; }
    }
}
