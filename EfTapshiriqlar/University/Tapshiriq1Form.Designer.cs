using System.Drawing;
using System.Windows.Forms;

namespace EfTapshiriqlar.University
{
    partial class Tapshiriq1Form
    {
        private System.ComponentModel.IContainer components = null;
        private GradesControl gradesControl1;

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
            this.gradesControl1 = new GradesControl();
            this.SuspendLayout();

            // gradesControl1
            this.gradesControl1.BackColor = Color.FromArgb(245, 247, 250);
            this.gradesControl1.Dock = DockStyle.Fill;
            this.gradesControl1.Location = new Point(0, 0);
            this.gradesControl1.Name = "gradesControl1";
            this.gradesControl1.Padding = new Padding(12);
            this.gradesControl1.Size = new Size(924, 581);
            this.gradesControl1.TabIndex = 0;

            // Tapshiriq1Form
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(924, 581);
            this.Controls.Add(this.gradesControl1);
            this.Name = "Tapshiriq1Form";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Tapşırıq 1 — Qiymət idarəetmə proqramı (Entity Framework)";
            this.ResumeLayout(false);
        }
    }
}
