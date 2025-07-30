using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hardware_Store
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Use custom ApplicationContext to track open forms
            Application.Run(new MultiFormContext());
        }
    }
    // Custom ApplicationContext that exits app when all forms are closed
    public class MultiFormContext : ApplicationContext
    {
        public MultiFormContext()
        {
            // Start with the first form
            Form1 mainForm = new Form1();
            mainForm.FormClosed += OnFormClosed;
            mainForm.Show();
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            // Exit app if no more open forms
            if (Application.OpenForms.Count == 0)
            {
                ExitThread(); // Properly closes the app
            }
        }
    }
}

