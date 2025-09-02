using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SutdentInfoSystem.Models
{
    public class CourseSchedules
    {
        [Key]
        public int ScheduleId { get; set; }

        #region Relation with teached course (1-M)
        public int TeachedCourseId { get; set; }

        [ForeignKey(nameof(TeachedCourseId))]
        public Course TeachedCourse { get; set; }
        #endregion

        #region Relation with Teaching Instructor
        public int TeachingInstructorId { get; set; }

        [ForeignKey(nameof(TeachingInstructorId))]
        public Instructor TeachingInstructor { get; set; }
        #endregion

        #region Relation With Class room
        public int ClassRoomId { get; set; }

        [ForeignKey(nameof(ClassRoomId))]
        public ClassRoom ClassRoom { get; set; }
        #endregion

        [Required]
        [StringLength(20)]
        public string DayOfWeek { get; set; }

        [Required]
        [Column(TypeName = "time")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Column(TypeName = "time")]
        public TimeSpan EndTime { get; set; }
    }
}
