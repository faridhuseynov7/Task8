using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfTapshiriqlar.Library
{
    public class Loan
    {
        public int LoanId { get; set; }

        public int BookId { get; set; }

        [ForeignKey(nameof(BookId))]
        public virtual Book Book { get; set; }

        public int MemberId { get; set; }

        [ForeignKey(nameof(MemberId))]
        public virtual Member Member { get; set; }

        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}
