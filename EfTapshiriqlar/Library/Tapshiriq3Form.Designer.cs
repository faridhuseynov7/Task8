using System.Drawing;
using System.Windows.Forms;

namespace EfTapshiriqlar.Library
{
    partial class Tapshiriq3Form
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpBook;
        private Label lblAuthor;
        private ComboBox cmbAuthor;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Button btnAddBook;
        private GroupBox grpBooksGrid;
        private DataGridView dgvBooks;
        private GroupBox grpLoan;
        private Label lblBook;
        private ComboBox cmbBook;
        private Label lblMember;
        private ComboBox cmbMember;
        private Button btnLoan;
        private Button btnReturn;
        private GroupBox grpLoansGrid;
        private DataGridView dgvLoans;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpBook = new System.Windows.Forms.GroupBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbAuthor = new System.Windows.Forms.ComboBox();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.grpBooksGrid = new System.Windows.Forms.GroupBox();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.grpLoan = new System.Windows.Forms.GroupBox();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnLoan = new System.Windows.Forms.Button();
            this.cmbMember = new System.Windows.Forms.ComboBox();
            this.lblMember = new System.Windows.Forms.Label();
            this.cmbBook = new System.Windows.Forms.ComboBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.grpLoansGrid = new System.Windows.Forms.GroupBox();
            this.dgvLoans = new System.Windows.Forms.DataGridView();
            this.grpBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.grpBooksGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.grpLoan.SuspendLayout();
            this.grpLoansGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
            this.SuspendLayout();
            // 
            // grpBook
            // 
            this.grpBook.Controls.Add(this.btnAddBook);
            this.grpBook.Controls.Add(this.numPrice);
            this.grpBook.Controls.Add(this.lblPrice);
            this.grpBook.Controls.Add(this.txtTitle);
            this.grpBook.Controls.Add(this.lblTitle);
            this.grpBook.Controls.Add(this.cmbAuthor);
            this.grpBook.Controls.Add(this.lblAuthor);
            this.grpBook.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBook.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBook.Location = new System.Drawing.Point(16, 15);
            this.grpBook.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBook.Name = "grpBook";
            this.grpBook.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBook.Size = new System.Drawing.Size(1253, 89);
            this.grpBook.TabIndex = 0;
            this.grpBook.TabStop = false;
            this.grpBook.Text = "Yeni kitab əlavə et";
            // 
            // btnAddBook
            // 
            this.btnAddBook.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnAddBook.Location = new System.Drawing.Point(993, 32);
            this.btnAddBook.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(173, 39);
            this.btnAddBook.TabIndex = 6;
            this.btnAddBook.Text = "Kitab əlavə et";
            this.btnAddBook.UseVisualStyleBackColor = true;
            // 
            // numPrice
            // 
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPrice.Location = new System.Drawing.Point(849, 37);
            this.numPrice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numPrice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(120, 29);
            this.numPrice.TabIndex = 5;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPrice.Location = new System.Drawing.Point(772, 39);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(64, 21);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Qiymət:";
            // 
            // txtTitle
            // 
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTitle.Location = new System.Drawing.Point(471, 36);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(279, 29);
            this.txtTitle.TabIndex = 3;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTitle.Location = new System.Drawing.Point(376, 39);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(73, 21);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Kitab adı:";
            // 
            // cmbAuthor
            // 
            this.cmbAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuthor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbAuthor.FormattingEnabled = true;
            this.cmbAuthor.Location = new System.Drawing.Point(95, 36);
            this.cmbAuthor.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbAuthor.Name = "cmbAuthor";
            this.cmbAuthor.Size = new System.Drawing.Size(259, 29);
            this.cmbAuthor.TabIndex = 1;
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAuthor.Location = new System.Drawing.Point(19, 39);
            this.lblAuthor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(61, 21);
            this.lblAuthor.TabIndex = 0;
            this.lblAuthor.Text = "Muellif;";
            // 
            // grpBooksGrid
            // 
            this.grpBooksGrid.Controls.Add(this.dgvBooks);
            this.grpBooksGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBooksGrid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBooksGrid.Location = new System.Drawing.Point(16, 104);
            this.grpBooksGrid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBooksGrid.Name = "grpBooksGrid";
            this.grpBooksGrid.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.grpBooksGrid.Size = new System.Drawing.Size(1253, 271);
            this.grpBooksGrid.TabIndex = 1;
            this.grpBooksGrid.TabStop = false;
            this.grpBooksGrid.Text = "Kitabların siyahısı ";
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.BackgroundColor = System.Drawing.Color.White;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBooks.Location = new System.Drawing.Point(11, 32);
            this.dgvBooks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.RowHeadersWidth = 51;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(1231, 229);
            this.dgvBooks.TabIndex = 0;
            // 
            // grpLoan
            // 
            this.grpLoan.Controls.Add(this.btnReturn);
            this.grpLoan.Controls.Add(this.btnLoan);
            this.grpLoan.Controls.Add(this.cmbMember);
            this.grpLoan.Controls.Add(this.lblMember);
            this.grpLoan.Controls.Add(this.cmbBook);
            this.grpLoan.Controls.Add(this.lblBook);
            this.grpLoan.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpLoan.Location = new System.Drawing.Point(16, 375);
            this.grpLoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpLoan.Name = "grpLoan";
            this.grpLoan.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpLoan.Size = new System.Drawing.Size(1253, 89);
            this.grpLoan.TabIndex = 2;
            this.grpLoan.TabStop = false;
            this.grpLoan.Text = "İcareye verme ve qaytarma";
            // 
            // btnReturn
            // 
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnReturn.Location = new System.Drawing.Point(920, 32);
            this.btnReturn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(200, 39);
            this.btnReturn.TabIndex = 5;
            this.btnReturn.Text = "Qaytarıldı işarələ";
            this.btnReturn.UseVisualStyleBackColor = true;
            // 
            // btnLoan
            // 
            this.btnLoan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLoan.Location = new System.Drawing.Point(747, 32);
            this.btnLoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLoan.Name = "btnLoan";
            this.btnLoan.Size = new System.Drawing.Size(160, 39);
            this.btnLoan.TabIndex = 4;
            this.btnLoan.Text = "İcarəyə ver";
            this.btnLoan.UseVisualStyleBackColor = true;
            // 
            // cmbMember
            // 
            this.cmbMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMember.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMember.FormattingEnabled = true;
            this.cmbMember.Location = new System.Drawing.Point(448, 36);
            this.cmbMember.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbMember.Name = "cmbMember";
            this.cmbMember.Size = new System.Drawing.Size(272, 29);
            this.cmbMember.TabIndex = 3;
            // 
            // lblMember
            // 
            this.lblMember.AutoSize = true;
            this.lblMember.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMember.Location = new System.Drawing.Point(395, 39);
            this.lblMember.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMember.Name = "lblMember";
            this.lblMember.Size = new System.Drawing.Size(39, 21);
            this.lblMember.TabIndex = 2;
            this.lblMember.Text = "Üzv:";
            // 
            // cmbBook
            // 
            this.cmbBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBook.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbBook.FormattingEnabled = true;
            this.cmbBook.Location = new System.Drawing.Point(80, 36);
            this.cmbBook.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbBook.Name = "cmbBook";
            this.cmbBook.Size = new System.Drawing.Size(292, 29);
            this.cmbBook.TabIndex = 1;
            // 
            // lblBook
            // 
            this.lblBook.AutoSize = true;
            this.lblBook.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBook.Location = new System.Drawing.Point(19, 39);
            this.lblBook.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(48, 21);
            this.lblBook.TabIndex = 0;
            this.lblBook.Text = "Kitab:";
            // 
            // grpLoansGrid
            // 
            this.grpLoansGrid.Controls.Add(this.dgvLoans);
            this.grpLoansGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLoansGrid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpLoansGrid.Location = new System.Drawing.Point(16, 464);
            this.grpLoansGrid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpLoansGrid.Name = "grpLoansGrid";
            this.grpLoansGrid.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.grpLoansGrid.Size = new System.Drawing.Size(1253, 310);
            this.grpLoansGrid.TabIndex = 3;
            this.grpLoansGrid.TabStop = false;
            this.grpLoansGrid.Text = "Hələ qaytarılmamış kitablar (ReturnDate == null)";
            // 
            // dgvLoans
            // 
            this.dgvLoans.AllowUserToAddRows = false;
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoans.Location = new System.Drawing.Point(11, 32);
            this.dgvLoans.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvLoans.MultiSelect = false;
            this.dgvLoans.Name = "dgvLoans";
            this.dgvLoans.ReadOnly = true;
            this.dgvLoans.RowHeadersVisible = false;
            this.dgvLoans.RowHeadersWidth = 51;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoans.Size = new System.Drawing.Size(1231, 268);
            this.dgvLoans.TabIndex = 0;
            // 
            // Tapshiriq3Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1285, 789);
            this.Controls.Add(this.grpLoansGrid);
            this.Controls.Add(this.grpLoan);
            this.Controls.Add(this.grpBooksGrid);
            this.Controls.Add(this.grpBook);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Tapshiriq3Form";
            this.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tapşırıq 3 — Kitabxana (Code First)";
            this.grpBook.ResumeLayout(false);
            this.grpBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.grpBooksGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.grpLoan.ResumeLayout(false);
            this.grpLoan.PerformLayout();
            this.grpLoansGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
