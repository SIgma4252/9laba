using _9laba.Forms;
using StudentsPhoto.Forms;
using System;
using System.Windows.Forms;

namespace _9laba
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new MainForm());
        }
    }
}