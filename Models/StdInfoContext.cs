using Microsoft.EntityFrameworkCore;

namespace SutdentInfoSystem.Models
{
    public class StdInfoContext:DbContext
    {
        public StdInfoContext(DbContextOptions<StdInfoContext> options):base(options) 
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Data Source=DESKTOP-8V6V1A0;Initial Catalog=StudentInfoSystem;Integrated Security=True;Encrypt=False");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StdInfoContext).Assembly);
        }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookLoans> BookLoans { get; set; }
        public DbSet<ClassRoom> ClassRooms { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseSchedules> CourseSchedules { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamResults> ExamResults { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Submissions> Submissions { get; set; }
    }
}
