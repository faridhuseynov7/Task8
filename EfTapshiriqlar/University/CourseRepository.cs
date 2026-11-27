using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace EfTapshiriqlar.University
{
    public class CourseRepository
    {
        public List<Course> GetAll(string sortBy = "Name")
        {
            using (var db = new UniversityContext())
            {
                IQueryable<Course> query = db.Courses;

                switch (sortBy)
                {
                    case "CreditsAsc":
                        query = query.OrderBy(c => c.Credits);
                        break;
                    case "CreditsDesc":
                        query = query.OrderByDescending(c => c.Credits);
                        break;
                    default:
                        query = query.OrderBy(c => c.CourseName);
                        break;
                }

                return query.ToList();
            }
        }

        public void Add(Course course)
        {
            using (var db = new UniversityContext())
            {
                db.Courses.Add(course);
                db.SaveChanges();
            }
        }

        public void Update(Course course)
        {
            using (var db = new UniversityContext())
            {
                db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Delete(int courseId)
        {
            using (var db = new UniversityContext())
            {
                var course = db.Courses.Find(courseId);
                if (course == null) return;

                db.Courses.Remove(course);
                db.SaveChanges();
            }
        }

        public int Count()
        {
            using (var db = new UniversityContext())
            {
                return db.Courses.Count();
            }
        }
    }
}
