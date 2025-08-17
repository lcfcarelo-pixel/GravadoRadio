using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GravadoRadio
{
    public static class UpdateManager
    {
        // URL onde o ficheiro com a informação da versão mais recente está alojado.
        // Numa aplicação real, este seria o URL do seu servidor.
        private const string VersionInfoUrl = "https://raw.githubusercontent.com/seu-usuario/seu-repositorio/main/version.json";

        /// <summary>
        /// Verifica se existe uma nova versão da aplicação online.
        /// </summary>
        public static async Task CheckForUpdates()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // Obtém a informação da versão do servidor.
                    string json = await client.GetStringAsync(VersionInfoUrl);
                    var onlineVersionInfo = JsonConvert.DeserializeObject<VersionInfo>(json);

                    // Obtém a versão atual da aplicação em execução.
                    Version currentVersion = Assembly.GetExecutingAssembly().GetName().Version;
                    Version onlineVersion = new Version(onlineVersionInfo.Version);

                    if (onlineVersion > currentVersion)
                    {
                        // Se a versão online for mais recente, pergunta ao utilizador se quer atualizar.
                        string message = $"Uma nova versão ({onlineVersion}) está disponível. A sua versão atual é {currentVersion}.\n\nDeseja ir para a página de download agora?";
                        if (MessageBox.Show(message, "Atualização Disponível", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            // Abre o link de download no navegador padrão.
                            Process.Start(new ProcessStartInfo(onlineVersionInfo.Url) { UseShellExecute = true });
                        }
                    }
                    else
                    {
                        MessageBox.Show("Você já tem a versão mais recente do software.", "Nenhuma Atualização", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível verificar as atualizações: {ex.Message}", "Erro de Atualização", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UserManager.LogActivity($"ERRO: Falha ao verificar atualizações: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Classe auxiliar para deserializar a informação do JSON do servidor.
    /// </summary>
    public class VersionInfo
    {
        public string Version { get; set; }
        public string Url { get; set; }
    }
}
