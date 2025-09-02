using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        #region one to many relation between this class and Student class
        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }
        #endregion

        #region one to many relation between this class and Course class
        public int CourseId { get; set; }

        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; } 
        #endregion

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Grade { get; set; }
    }
}
