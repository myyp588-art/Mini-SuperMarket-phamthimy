namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using (var loginForm = new FormLogin())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        SessionManager.ClearSession();
                        return;
                    }
                }

                using var shell = new FormMainShell();
                Application.Run(shell);
                if (!shell.LogoutRequested)
                {
                    return;
                }
            }
        }
    }
}
