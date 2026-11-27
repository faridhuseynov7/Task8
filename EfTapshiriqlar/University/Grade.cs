using System.ComponentModel.DataAnnotations.Schema;

namespace EfTapshiriqlar.University
{
    public class Grade
    {
        public int GradeId { get; set; }

        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public virtual Student Student { get; set; }

        public int CourseId { get; set; }

        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; }

        public int Score { get; set; }
    }
}
