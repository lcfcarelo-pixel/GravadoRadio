using System;
using System.Windows.Forms;

namespace GravadoRadio
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DatabaseManager.InitializeDatabase();
            Localization.Initialize();
            ThemeManager.Initialize();
            UserManager.Initialize();

            UserManager.LogActivity("Aplicação iniciada.");

            // --- INTEGRAÇÃO DA LICENÇA ---
            // Verifica a licença antes de executar qualquer outra coisa.
            if (!LicenseManager.CheckLicense())
            {
                UserManager.LogActivity("Verificação de licença falhou. A encerrar aplicação.");
                Application.Exit(); // Encerra a aplicação se a licença não for válida.
                return;
            }

            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                UserManager.LogActivity($"Utilizador '{loginForm.LoggedInUser.Username}' iniciou sessão com sucesso.");
                Application.Run(new MainForm(loginForm.LoggedInUser));
            }

            UserManager.LogActivity("Aplicação encerrada.");
        }
    }
}
