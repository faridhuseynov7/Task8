using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EfTapshiriqlar.Library
{
    public class Author
    {
        public Author()
        {
            Books = new HashSet<Book>();
        }

        public int AuthorId { get; set; }

        [Required(ErrorMessage = "Müəllifin adı mütləqdir")]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(60)]
        public string Country { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }
}
