using System;
using System.Windows.Forms;

namespace Tyuiu.GaitovaAA.Sprint7.Project.V5
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain());
        }
    }
}