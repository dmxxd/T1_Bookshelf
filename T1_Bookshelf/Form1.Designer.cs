using System;
using System.Drawing;
using System.Windows.Forms;

namespace T1_Bookshelf
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnCreateMyBook;
        private Button btnCreateUnknownBook;
        private Button btnClear;
        private ListBox listBoxInfo;
        private Label label1;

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
            this.btnCreateMyBook = new Button();
            this.btnCreateUnknownBook = new Button();
            this.btnClear = new Button();
            this.listBoxInfo = new ListBox();
            this.label1 = new Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            this.label1.Location = new Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(160, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Книжная полка";

            this.btnCreateMyBook.Location = new Point(15, 40);
            this.btnCreateMyBook.Name = "btnCreateMyBook";
            this.btnCreateMyBook.Size = new Size(150, 40);
            this.btnCreateMyBook.TabIndex = 1;
            this.btnCreateMyBook.Text = "Создать myBook";
            this.btnCreateMyBook.UseVisualStyleBackColor = true;
            this.btnCreateMyBook.Click += new EventHandler(this.btnCreateMyBook_Click);

            this.btnCreateUnknownBook.Location = new Point(180, 40);
            this.btnCreateUnknownBook.Name = "btnCreateUnknownBook";
            this.btnCreateUnknownBook.Size = new Size(150, 40);
            this.btnCreateUnknownBook.TabIndex = 2;
            this.btnCreateUnknownBook.Text = "Создать unknownBook";
            this.btnCreateUnknownBook.UseVisualStyleBackColor = true;
            this.btnCreateUnknownBook.Click += new EventHandler(this.btnCreateUnknownBook_Click);

            this.listBoxInfo.Location = new Point(15, 100);
            this.listBoxInfo.Name = "listBoxInfo";
            this.listBoxInfo.Size = new Size(315, 160);
            this.listBoxInfo.TabIndex = 3;

            this.btnClear.Location = new Point(15, 280);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(100, 30);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(354, 341);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.listBoxInfo);
            this.Controls.Add(this.btnCreateUnknownBook);
            this.Controls.Add(this.btnCreateMyBook);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Книжная полка";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}