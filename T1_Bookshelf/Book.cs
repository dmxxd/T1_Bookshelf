using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T1_Bookshelf
{
    internal class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        public void GetInfo(ListBox listBox)
        {
            listBox.Items.Add($"«{title}», {author} ({year})");
        }
    }
}
