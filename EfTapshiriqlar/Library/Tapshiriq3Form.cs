using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace EfTapshiriqlar.Library
{
    public partial class Tapshiriq3Form : Form
    {
        public Tapshiriq3Form()
        {
            InitializeComponent();

            Load += (s, e) => RefreshData();
            btnAddBook.Click += (s, e) => AddBook();
            btnLoan.Click += (s, e) => LoanBook();
            btnReturn.Click += (s, e) => ReturnBook();
        }

        private void RefreshData()
        {
            using (var db = new LibraryContext())
            {
                cmbAuthor.DataSource = db.Authors.OrderBy(a => a.FullName).ToList();
                cmbAuthor.DisplayMember = "FullName";
                cmbAuthor.ValueMember = "AuthorId";

                var books = db.Books.Include(b => b.Author).OrderBy(b => b.Title).ToList();
                dgvBooks.DataSource = books.Select(b => new
                {
                    b.BookId,
                    Kitab = b.Title,
                    Muellif = b.Author.FullName,
                    Qiymet = b.Price
                }).ToList();

                if (dgvBooks.Columns["BookId"] != null) dgvBooks.Columns["BookId"].Visible = false;
                if (dgvBooks.Columns["Kitab"] != null) dgvBooks.Columns["Kitab"].HeaderText = "Kitabın adı";
                if (dgvBooks.Columns["Muellif"] != null) dgvBooks.Columns["Muellif"].HeaderText = "Müəllif";
                if (dgvBooks.Columns["Qiymet"] != null) dgvBooks.Columns["Qiymet"].HeaderText = "Qiymət (AZN)";

                cmbBook.DataSource = books;
                cmbBook.DisplayMember = "Title";
                cmbBook.ValueMember = "BookId";

                cmbMember.DataSource = db.Members.OrderBy(m => m.FullName).ToList();
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember = "MemberId";

                dgvLoans.DataSource = db.Loans
                    .Include(l => l.Book)
                    .Include(l => l.Member)
                    .Where(l => l.ReturnDate == null)
                    .Select(l => new
                    {
                        l.LoanId,
                        Kitab = l.Book.Title,
                        Uzv = l.Member.FullName,
                        Tarix = l.LoanDate
                    }).ToList();

                if (dgvLoans.Columns["LoanId"] != null) dgvLoans.Columns["LoanId"].Visible = false;
                if (dgvLoans.Columns["Kitab"] != null) dgvLoans.Columns["Kitab"].HeaderText = "Kitab";
                if (dgvLoans.Columns["Uzv"] != null) dgvLoans.Columns["Uzv"].HeaderText = "Üzv";
                if (dgvLoans.Columns["Tarix"] != null) dgvLoans.Columns["Tarix"].HeaderText = "Verilmə tarixi";
            }
        }

        private void AddBook()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || cmbAuthor.SelectedValue == null)
            {
                MessageBox.Show("Müəllifi və kitab adını daxil edin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new LibraryContext())
            {
                db.Books.Add(new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Price = numPrice.Value,
                    AuthorId = (int)cmbAuthor.SelectedValue
                });
                db.SaveChanges();
            }

            txtTitle.Clear();
            numPrice.Value = 0;
            RefreshData();
        }

        private void LoanBook()
        {
            if (cmbBook.SelectedValue == null || cmbMember.SelectedValue == null)
            {
                MessageBox.Show("Kitab və üzv seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new LibraryContext())
            {
                db.Loans.Add(new Loan
                {
                    BookId = (int)cmbBook.SelectedValue,
                    MemberId = (int)cmbMember.SelectedValue,
                    LoanDate = DateTime.Now,
                    ReturnDate = null
                });
                db.SaveChanges();
            }

            RefreshData();
        }

        private void ReturnBook()
        {
            if (dgvLoans.CurrentRow == null)
            {
                MessageBox.Show("Qaytarmaq üçün cədvəldən icarə sətri seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int loanId = (int)dgvLoans.CurrentRow.Cells["LoanId"].Value;
            using (var db = new LibraryContext())
            {
                var loan = db.Loans.Find(loanId);
                if (loan != null && loan.ReturnDate == null)
                {
                    loan.ReturnDate = DateTime.Now;
                    db.SaveChanges();
                }
            }

            RefreshData();
        }
    }
}
