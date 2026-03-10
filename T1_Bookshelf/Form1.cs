using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T1_Bookshelf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreateMyBook_Click(object sender, EventArgs e)
        {
            Book myBook = new Book();
            myBook.title = "Война и мир";
            myBook.author = "Лев Толстой";
            myBook.year = 1869;

            listBoxInfo.Items.Add("myBook:");
            myBook.GetInfo(listBoxInfo);
            listBoxInfo.Items.Add("");
        }

        private void btnCreateUnknownBook_Click(object sender, EventArgs e)
        {
            Book unknownBook = new Book();

            listBoxInfo.Items.Add("unknownBook:");
            unknownBook.GetInfo(listBoxInfo);
            listBoxInfo.Items.Add("");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBoxInfo.Items.Clear();
        }
    }
}