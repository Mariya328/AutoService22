using System;
using System.Windows.Forms;
using Unity;

namespace AutoService22.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var container = DependencyContainer.Create();
            Application.Run(container.Resolve<MainForm>());
        }
    }
}