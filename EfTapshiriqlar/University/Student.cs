using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EfTapshiriqlar.University
{
    public class Student
    {
        public Student()
        {
            Grades = new HashSet<Grade>();
        }

        public int StudentId { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public virtual ICollection<Grade> Grades { get; set; }
    }
}
