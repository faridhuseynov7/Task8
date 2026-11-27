using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EfTapshiriqlar.University
{
    public class Course
    {
        public Course()
        {
            Grades = new HashSet<Grade>();
        }

        public int CourseId { get; set; }

        [Required, MaxLength(100)]
        public string CourseName { get; set; }

        public int Credits { get; set; }

        public virtual ICollection<Grade> Grades { get; set; }
    }
}
