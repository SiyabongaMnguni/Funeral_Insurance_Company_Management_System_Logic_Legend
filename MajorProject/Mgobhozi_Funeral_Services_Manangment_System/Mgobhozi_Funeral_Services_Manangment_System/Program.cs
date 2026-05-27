using System;
using System.Windows.Forms;

namespace Mgobhozi_Funeral_Services_Manangment_System
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ── Step 1: Show Welcome/Splash Screen ────────────────────
            WelcomePage welcome = new WelcomePage();
            welcome.ShowDialog(); // waits until welcome closes

            // ── Step 2: Show Login ────────────────────────────────────
            LoginForm login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK)
            {
                // User closed login without success - exit app
                Application.Exit();
                return;
            }

            // ── Step 3: Run Main Menu(stays open for entire session) ──
            
            Application.Run(new Menu());
        }
    }
}