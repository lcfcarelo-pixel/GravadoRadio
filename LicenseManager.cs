using Microsoft.Win32;
using System;
using System.Windows.Forms;

namespace GravadoRadio
{
    public static class LicenseManager
    {
        // O caminho no Registo do Windows onde a informação da licença será guardada.
        private const string RegistryPath = @"SOFTWARE\GravadoRadio";
        private const string RegistryValueName = "LicenseExpiry";

        /// <summary>
        /// O ponto de entrada principal para a verificação da licença.
        /// É chamado quando a aplicação arranca.
        /// </summary>
        /// <returns>True se a licença for válida, False caso contrário.</returns>
        public static bool CheckLicense()
        {
            DateTime? expiryDate = GetExpiryDate();

            if (!expiryDate.HasValue)
            {
                // Se não há data de expiração, significa que nunca foi ativado.
                // Mostra o formulário de ativação.
                using (var activationForm = new ActivationForm())
                {
                    if (activationForm.ShowDialog() != DialogResult.OK)
                    {
                        MessageBox.Show("A ativação é necessária para usar o software.", "Ativação Necessária", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false; // Utilizador cancelou a ativação.
                    }
                    // Re-verifica a licença após a tentativa de ativação.
                    expiryDate = GetExpiryDate();
                }
            }

            if (expiryDate.HasValue && DateTime.Now > expiryDate.Value)
            {
                MessageBox.Show("A sua licença expirou. Por favor, renove a sua licença.", "Licença Expirada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false; // Licença expirou.
            }

            // Se chegamos aqui, a licença é válida.
            return true;
        }

        /// <summary>
        /// Tenta ativar o software com a chave fornecida.
        /// </summary>
        /// <param name="licenseKey">A chave de licença inserida pelo utilizador.</param>
        /// <returns>True se a ativação for bem-sucedida.</returns>
        public static bool Activate(string licenseKey)
        {
            // --- LÓGICA DE VALIDAÇÃO DA CHAVE ---
            // Numa aplicação real, isto iria contactar um servidor web para validar a chave.
            // Para este exemplo, vamos aceitar uma chave de "trial" de 30 dias.
            if (licenseKey.Trim().Equals("GRAVADORADIO-TRIAL-30DIAS", StringComparison.OrdinalIgnoreCase))
            {
                DateTime expiryDate = DateTime.Now.AddDays(30);
                SaveExpiryDate(expiryDate);
                MessageBox.Show($"Software ativado com sucesso! A sua licença de avaliação expira em {expiryDate:dd/MM/yyyy}.", "Ativação Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }

            // Se a chave for inválida.
            MessageBox.Show("A chave de licença inserida é inválida.", "Erro de Ativação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        /// <summary>
        /// Lê a data de expiração do Registo do Windows.
        /// </summary>
        private static DateTime? GetExpiryDate()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryPath))
                {
                    if (key != null)
                    {
                        object value = key.GetValue(RegistryValueName);
                        if (value != null)
                        {
                            // O valor é guardado em formato "Ticks" para ser independente da linguagem.
                            return new DateTime(long.Parse(value.ToString()));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Regista o erro se algo correr mal ao ler o registo.
                UserManager.LogActivity($"ERRO: Falha ao ler a informação da licença do registo: {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// Guarda a data de expiração no Registo do Windows.
        /// </summary>
        private static void SaveExpiryDate(DateTime expiryDate)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath))
                {
                    // Guarda a data como "Ticks" (um número longo) para evitar problemas de formato.
                    key.SetValue(RegistryValueName, expiryDate.Ticks);
                }
            }
            catch (Exception ex)
            {
                UserManager.LogActivity($"ERRO: Falha ao guardar a informação da licença no registo: {ex.Message}");
            }
        }
    }
}
