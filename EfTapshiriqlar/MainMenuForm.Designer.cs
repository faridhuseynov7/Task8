using System.Drawing;
using System.Windows.Forms;

namespace EfTapshiriqlar
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Button btnTapshiriq1;
        private Button btnTapshiriq2;
        private Button btnTapshiriq3;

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
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnTapshiriq1 = new System.Windows.Forms.Button();
            this.btnTapshiriq2 = new System.Windows.Forms.Button();
            this.btnTapshiriq3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblHeader.Location = new System.Drawing.Point(37, 25);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(144, 28);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Bolmeni secin";
            // 
            // btnTapshiriq1
            // 
            this.btnTapshiriq1.BackColor = System.Drawing.Color.White;
            this.btnTapshiriq1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTapshiriq1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTapshiriq1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTapshiriq1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnTapshiriq1.Location = new System.Drawing.Point(37, 69);
            this.btnTapshiriq1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTapshiriq1.Name = "btnTapshiriq1";
            this.btnTapshiriq1.Size = new System.Drawing.Size(517, 69);
            this.btnTapshiriq1.TabIndex = 1;
            this.btnTapshiriq1.Text = "Tapşırıq 1 — Qiymət idarəetmə proqramı (EF)";
            this.btnTapshiriq1.UseVisualStyleBackColor = false;
            // 
            // btnTapshiriq2
            // 
            this.btnTapshiriq2.BackColor = System.Drawing.Color.White;
            this.btnTapshiriq2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTapshiriq2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTapshiriq2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTapshiriq2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnTapshiriq2.Location = new System.Drawing.Point(37, 153);
            this.btnTapshiriq2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTapshiriq2.Name = "btnTapshiriq2";
            this.btnTapshiriq2.Size = new System.Drawing.Size(517, 69);
            this.btnTapshiriq2.TabIndex = 2;
            this.btnTapshiriq2.Text = "Tapşırıq 2 — Fənlər üçün CRUD (CourseRepository)";
            this.btnTapshiriq2.UseVisualStyleBackColor = false;
            // 
            // btnTapshiriq3
            // 
            this.btnTapshiriq3.BackColor = System.Drawing.Color.White;
            this.btnTapshiriq3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTapshiriq3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTapshiriq3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTapshiriq3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnTapshiriq3.Location = new System.Drawing.Point(37, 236);
            this.btnTapshiriq3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTapshiriq3.Name = "btnTapshiriq3";
            this.btnTapshiriq3.Size = new System.Drawing.Size(517, 69);
            this.btnTapshiriq3.TabIndex = 3;
            this.btnTapshiriq3.Text = "Tapşırıq 3 — Kitabxana (Code First)";
            this.btnTapshiriq3.UseVisualStyleBackColor = false;
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(592, 340);
            this.Controls.Add(this.btnTapshiriq3);
            this.Controls.Add(this.btnTapshiriq2);
            this.Controls.Add(this.btnTapshiriq1);
            this.Controls.Add(this.lblHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Entity Framework 6 — Tapşırıqlar Menyusu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
