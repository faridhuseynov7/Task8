using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfTapshiriqlar.Library
{
    public class Member
    {
        public Member()
        {
            Loans = new HashSet<Loan>();
        }

        public int MemberId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(120)]
        [Index(IsUnique = true)]
        public string Email { get; set; }

        public virtual ICollection<Loan> Loans { get; set; }
    }
}
