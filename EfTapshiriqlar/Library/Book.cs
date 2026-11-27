using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfTapshiriqlar.Library
{
    public class Book
    {
        public Book()
        {
            Loans = new HashSet<Loan>();
        }

        public int BookId { get; set; }

        [Required(ErrorMessage = "Kitabın adı mütləqdir")]
        [MaxLength(150)]
        public string Title { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        public int AuthorId { get; set; }

        [ForeignKey(nameof(AuthorId))]
        public virtual Author Author { get; set; }

        public virtual ICollection<Loan> Loans { get; set; }
    }
}
