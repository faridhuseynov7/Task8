using System;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;

namespace EfTapshiriqlar.University
{
    public partial class GradesControl : UserControl
    {
        private int? _selectedGradeId;
        private bool _isLoading;

        public GradesControl()
        {
            InitializeComponent();

            Load += (s, e) =>
            {
                if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
                ReloadData();
            };
            dgvGrades.SelectionChanged += DgvGrades_SelectionChanged;

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ResetSelection();
        }

        public void ReloadData()
        {
            _isLoading = true;
            try
            {
                int? prevStudentId = cmbStudents.SelectedValue is int sId ? sId : (int?)null;
                int? prevCourseId = cmbCourses.SelectedValue is int cId ? cId : (int?)null;

                using (var db = new UniversityContext())
                {
                    var students = db.Students
                        .OrderBy(s => s.LastName)
                        .ThenBy(s => s.FirstName)
                        .ToList();

                    cmbStudents.DisplayMember = "FullName";
                    cmbStudents.ValueMember = "StudentId";
                    cmbStudents.DataSource = students;

                    var courses = db.Courses
                        .OrderBy(c => c.CourseName)
                        .ToList();

                    cmbCourses.DisplayMember = "CourseName";
                    cmbCourses.ValueMember = "CourseId";
                    cmbCourses.DataSource = courses;

                    if (prevStudentId.HasValue && students.Any(s => s.StudentId == prevStudentId.Value))
                        cmbStudents.SelectedValue = prevStudentId.Value;

                    if (prevCourseId.HasValue && courses.Any(c => c.CourseId == prevCourseId.Value))
                        cmbCourses.SelectedValue = prevCourseId.Value;

                    var rows = db.Grades
                        .Include(g => g.Student)
                        .Include(g => g.Course)
                        .OrderByDescending(g => g.GradeId)
                        .Select(g => new
                        {
                            g.GradeId,
                            g.StudentId,
                            g.CourseId,
                            Telebe = g.Student.FirstName + " " + g.Student.LastName,
                            Fenn = g.Course.CourseName,
                            Qiymet = g.Score
                        })
                        .ToList();

                    dgvGrades.DataSource = rows;

                    if (dgvGrades.Columns["GradeId"] != null) dgvGrades.Columns["GradeId"].Visible = false;
                    if (dgvGrades.Columns["StudentId"] != null) dgvGrades.Columns["StudentId"].Visible = false;
                    if (dgvGrades.Columns["CourseId"] != null) dgvGrades.Columns["CourseId"].Visible = false;

                    if (dgvGrades.Columns["Telebe"] != null) dgvGrades.Columns["Telebe"].HeaderText = "Tələbənin adı";
                    if (dgvGrades.Columns["Fenn"] != null) dgvGrades.Columns["Fenn"].HeaderText = "Fənnin adı";
                    if (dgvGrades.Columns["Qiymet"] != null) dgvGrades.Columns["Qiymet"].HeaderText = "Qiymət";
                }
            }
            finally
            {
                _isLoading = false;
            }

            UpdateSelectedStudentAverage();
        }

        private void UpdateSelectedStudentAverage()
        {
            if (!(cmbStudents.SelectedValue is int studentId))
            {
                lblAverage.Text = "Orta bal: Qiymət yoxdur";
                return;
            }

            using (var db = new UniversityContext())
            {
                var student = db.Students.Find(studentId);
                string studentName = student != null ? $"{student.FirstName} {student.LastName}" : "Tələbə";

                bool hasGrades = db.Grades.Any(g => g.StudentId == studentId);
                if (!hasGrades)
                {
                    lblAverage.Text = $"{studentName} — Orta bal: Qiymət yoxdur";
                    return;
                }

                double avg = db.Grades
                    .Where(g => g.StudentId == studentId)
                    .Average(g => g.Score);

                lblAverage.Text = $"{studentName} — Orta bal: {avg:0.00}";
            }
        }

        private void DgvGrades_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading || dgvGrades.CurrentRow == null) return;

            var row = dgvGrades.CurrentRow;
            if (row.Cells["GradeId"]?.Value == null) return;

            _selectedGradeId = Convert.ToInt32(row.Cells["GradeId"].Value);

            _isLoading = true;
            try
            {
                if (row.Cells["StudentId"]?.Value != null)
                    cmbStudents.SelectedValue = Convert.ToInt32(row.Cells["StudentId"].Value);

                if (row.Cells["CourseId"]?.Value != null)
                    cmbCourses.SelectedValue = Convert.ToInt32(row.Cells["CourseId"].Value);

                if (row.Cells["Qiymet"]?.Value != null)
                    numScore.Value = Convert.ToDecimal(row.Cells["Qiymet"].Value);
            }
            finally
            {
                _isLoading = false;
            }

            UpdateSelectedStudentAverage();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!(cmbStudents.SelectedValue is int studentId) || !(cmbCourses.SelectedValue is int courseId))
            {
                MessageBox.Show("Zəhmət olmasa tələbə və fənn seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new UniversityContext())
            {
                db.Grades.Add(new Grade
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    Score = (int)numScore.Value
                });
                db.SaveChanges();
            }

            ResetSelection();
            ReloadData();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedGradeId.HasValue)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən qiymət sətri seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!(cmbStudents.SelectedValue is int studentId) || !(cmbCourses.SelectedValue is int courseId))
                return;

            using (var db = new UniversityContext())
            {
                var grade = db.Grades.Find(_selectedGradeId.Value);
                if (grade == null) return;

                grade.StudentId = studentId;
                grade.CourseId = courseId;
                grade.Score = (int)numScore.Value;
                db.SaveChanges();
            }

            ResetSelection();
            ReloadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedGradeId.HasValue)
            {
                MessageBox.Show("Silmək üçün cədvəldən qiymət sətri seçin.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Seçilmiş qiyməti silmək istədiyinizə əminsiniz?", "Təsdiq",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (var db = new UniversityContext())
            {
                var grade = db.Grades.Find(_selectedGradeId.Value);
                if (grade != null)
                {
                    db.Grades.Remove(grade);
                    db.SaveChanges();
                }
            }

            ResetSelection();
            ReloadData();
        }

        private void ResetSelection()
        {
            _selectedGradeId = null;
            numScore.Value = 85;
            dgvGrades.ClearSelection();
        }
    }
}
