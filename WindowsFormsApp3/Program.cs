using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using WindowsFormsApp3.Forms;
using WindowsFormsApp3.Services;

namespace WindowsFormsApp3
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }
                var repo = new RateRepository();
                var errors = new List<string>();
                repo.LoadFolder(Path.Combine(Application.StartupPath, "Data"), errors);
                var converter = new ConversionService(repo);

                using (var main = new MainForm(repo, converter))
                {
                    main.ShowDialog();
                    if (main.DialogResult != DialogResult.Retry) return;
                }
            }
        }
    }
}