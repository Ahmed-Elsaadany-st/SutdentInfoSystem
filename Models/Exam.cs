using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Exam
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime ExamDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }
        #region Relation with course 1-M
        public int CourseId { get; set; }

        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }
        #endregion
        #region 1-M Relation with ExamResult
        public ICollection<ExamResults> examResults  { get; set; }
        #endregion
    }
}
