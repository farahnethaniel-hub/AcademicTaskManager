using System;
using System.Windows.Forms;

namespace AcademicTaskManager
{
    static class Program
    {
        // The main starting point of the application
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // This starts the program by opening our GUI window dashboard (Form1)
            Application.Run(new Form1());
        }
    }
}