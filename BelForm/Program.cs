using System;
using System.IO;
using System.Windows.Forms;

namespace BeltelecomApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Путь к проекту: на 3 уровня выше bin\net10.0-windows\
            string projectDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));

            AppDomain.CurrentDomain.SetData("DataDirectory", projectDir);

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
