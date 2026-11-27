using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EfTapshiriqlar.University
{
    public class UniversityContext : DbContext
    {
        static UniversityContext()
        {
            Database.SetInitializer(new UniversityInitializer());
        }

        public UniversityContext() : base("name=UniversityContext")
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }

    public class UniversityInitializer : CreateDatabaseIfNotExists<UniversityContext>
    {
        protected override void Seed(UniversityContext context)
        {
            var s1 = new Student { FirstName = "Əli", LastName = "Məmmədov" };
            var s2 = new Student { FirstName = "Leyla", LastName = "Hüseynova" };
            var s3 = new Student { FirstName = "Murad", LastName = "Əliyev" };
            var s4 = new Student { FirstName = "Aysel", LastName = "Quliyeva" };
            context.Students.AddRange(new List<Student> { s1, s2, s3, s4 });

            var c1 = new Course { CourseName = "Verilənlər Bazaları (SQL)", Credits = 6 };
            var c2 = new Course { CourseName = "Obyekt Yönümlü Proqramlaşdırma", Credits = 5 };
            var c3 = new Course { CourseName = "Alqoritmlər və Verilənlər Strukturu", Credits = 6 };
            var c4 = new Course { CourseName = "Əməliyyat Sistemləri", Credits = 4 };
            context.Courses.AddRange(new List<Course> { c1, c2, c3, c4 });

            context.SaveChanges();

            context.Grades.AddRange(new List<Grade>
            {
                new Grade { StudentId = s1.StudentId, CourseId = c1.CourseId, Score = 92 },
                new Grade { StudentId = s1.StudentId, CourseId = c2.CourseId, Score = 88 },
                new Grade { StudentId = s2.StudentId, CourseId = c1.CourseId, Score = 95 },
                new Grade { StudentId = s3.StudentId, CourseId = c3.CourseId, Score = 76 }
            });
            context.SaveChanges();
        }
    }
}
