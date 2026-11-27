using System.Drawing;
using System.Windows.Forms;

namespace EfTapshiriqlar.University
{
    partial class Tapshiriq2Form
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabMain;
        private TabPage tabGrades;
        private GradesControl gradesControl1;
        private TabPage tabCourses;
        private CoursesControl coursesControl1;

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
            this.tabMain = new TabControl();
            this.tabGrades = new TabPage();
            this.gradesControl1 = new GradesControl();
            this.tabCourses = new TabPage();
            this.coursesControl1 = new CoursesControl();
            this.tabMain.SuspendLayout();
            this.tabGrades.SuspendLayout();
            this.tabCourses.SuspendLayout();
            this.SuspendLayout();

            // tabMain
            this.tabMain.Controls.Add(this.tabGrades);
            this.tabMain.Controls.Add(this.tabCourses);
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Font = new Font("Segoe UI", 9.5F);
            this.tabMain.Location = new Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new Size(924, 581);
            this.tabMain.TabIndex = 0;

            // tabGrades
            this.tabGrades.Controls.Add(this.gradesControl1);
            this.tabGrades.Location = new Point(4, 25);
            this.tabGrades.Name = "tabGrades";
            this.tabGrades.Padding = new Padding(3);
            this.tabGrades.Size = new Size(916, 552);
            this.tabGrades.TabIndex = 0;
            this.tabGrades.Text = "Qiymətlər";
            this.tabGrades.UseVisualStyleBackColor = true;

            // gradesControl1
            this.gradesControl1.BackColor = Color.FromArgb(245, 247, 250);
            this.gradesControl1.Dock = DockStyle.Fill;
            this.gradesControl1.Location = new Point(3, 3);
            this.gradesControl1.Name = "gradesControl1";
            this.gradesControl1.Padding = new Padding(12);
            this.gradesControl1.Size = new Size(910, 546);
            this.gradesControl1.TabIndex = 0;

            // tabCourses
            this.tabCourses.Controls.Add(this.coursesControl1);
            this.tabCourses.Location = new Point(4, 25);
            this.tabCourses.Name = "tabCourses";
            this.tabCourses.Padding = new Padding(3);
            this.tabCourses.Size = new Size(916, 552);
            this.tabCourses.TabIndex = 1;
            this.tabCourses.Text = "Fənlər";
            this.tabCourses.UseVisualStyleBackColor = true;

            // coursesControl1
            this.coursesControl1.BackColor = Color.FromArgb(245, 247, 250);
            this.coursesControl1.Dock = DockStyle.Fill;
            this.coursesControl1.Location = new Point(3, 3);
            this.coursesControl1.Name = "coursesControl1";
            this.coursesControl1.Padding = new Padding(12);
            this.coursesControl1.Size = new Size(910, 546);
            this.coursesControl1.TabIndex = 0;

            // Tapshiriq2Form
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(924, 581);
            this.Controls.Add(this.tabMain);
            this.Name = "Tapshiriq2Form";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Tapşırıq 2 — Fənlər üçün CRUD (CourseRepository)";
            this.tabMain.ResumeLayout(false);
            this.tabGrades.ResumeLayout(false);
            this.tabCourses.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}