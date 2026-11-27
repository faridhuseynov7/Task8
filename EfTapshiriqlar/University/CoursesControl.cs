using System;
using System.ComponentModel;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EfTapshiriqlar.University
{
    public partial class CoursesControl : UserControl
    {
        private readonly CourseRepository _repo = new CourseRepository();
        private int? _selectedCourseId;
        private bool _isLoading;

        public event EventHandler DataChanged;

        public CoursesControl()
        {
            InitializeComponent();
            InitSortCombo();

            Load += (s, e) =>
            {
                if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
                RefreshCourses();
            };
            dgvCourses.SelectionChanged += DgvCourses_SelectionChanged;

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();
        }

        private void InitSortCombo()
        {
            _isLoading = true;
            try
            {
                cmbSort.Items.Clear();
                cmbSort.Items.Add(new SortOption("Ada görə (A-Z)", "Name"));
                cmbSort.Items.Add(new SortOption("Kreditə görə (Artan)", "CreditsAsc"));
                cmbSort.Items.Add(new SortOption("Kreditə görə (Azalan)", "CreditsDesc"));
                cmbSort.DisplayMember = "Text";
                cmbSort.ValueMember = "Key";
                cmbSort.SelectedIndex = 0;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private string GetSortKey()
        {
            return (cmbSort.SelectedItem as SortOption)?.Key ?? "Name";
        }

        private void RefreshCourses()
        {
            _isLoading = true;
            try
            {
                var list = _repo.GetAll(GetSortKey());
                dgvCourses.DataSource = list;

                if (dgvCourses.Columns["CourseId"] != null)
                {
                    dgvCourses.Columns["CourseId"].HeaderText = "ID";
                    dgvCourses.Columns["CourseId"].FillWeight = 25;
                }
                if (dgvCourses.Columns["CourseName"] != null)
                {
                    dgvCourses.Columns["CourseName"].HeaderText = "Fənnin adı";
                    dgvCourses.Columns["CourseName"].FillWeight = 100;
                }
                if (dgvCourses.Columns["Credits"] != null)
                {
                    dgvCourses.Columns["Credits"].HeaderText = "Kredit";
                    dgvCourses.Columns["Credits"].FillWeight = 35;
                }
                if (dgvCourses.Columns["Grades"] != null)
                {
                    dgvCourses.Columns["Grades"].Visible = false;
                }

                lblCount.Text = $"Fənlərin sayı: {_repo.Count()}";
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void DgvCourses_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading || dgvCourses.CurrentRow == null) return;

            if (dgvCourses.CurrentRow.DataBoundItem is Course course)
            {
                _selectedCourseId = course.CourseId;
                txtCourseName.Text = course.CourseName;
                numCredits.Value = Math.Max(numCredits.Minimum, Math.Min(numCredits.Maximum, course.Credits));
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = txtCourseName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Fənn adını daxil edin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repo.Add(new Course
            {
                CourseName = name,
                Credits = (int)numCredits.Value
            });

            ClearForm();
            RefreshCourses();
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedCourseId.HasValue)
            {
                MessageBox.Show("Yeniləmək üçün siyahıdan fənn seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = txtCourseName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Fənn adı boş ola bilməz.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repo.Update(new Course
            {
                CourseId = _selectedCourseId.Value,
                CourseName = name,
                Credits = (int)numCredits.Value
            });

            ClearForm();
            RefreshCourses();
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedCourseId.HasValue)
            {
                MessageBox.Show("Silmək üçün siyahıdan fənn seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Seçilmiş fənni silmək istədiyinizə əminsiniz?", "Təsdiq",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _repo.Delete(_selectedCourseId.Value);
            }
            catch (DbUpdateException ex)
            {
                var sqlEx = ex.InnerException?.InnerException as SqlException;
                string msg = (sqlEx != null && sqlEx.Number == 547)
                    ? "Bu fənnə aid qiymətlər mövcud olduğu üçün silinə bilməz!"
                    : $"Baza xətası: {ex.InnerException?.InnerException?.Message ?? ex.Message}";

                MessageBox.Show(msg, "Silinmə mümkün olmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ClearForm();
            RefreshCourses();
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ClearForm()
        {
            _selectedCourseId = null;
            txtCourseName.Clear();
            numCredits.Value = 4;
            dgvCourses.ClearSelection();
        }

        private sealed class SortOption
        {
            public string Text { get; }
            public string Key { get; }

            public SortOption(string text, string key)
            {
                Text = text;
                Key = key;
            }
        }
    }
}