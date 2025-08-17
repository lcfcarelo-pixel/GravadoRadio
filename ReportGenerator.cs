using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GravadoRadio
{
    // --- GERADOR DE RELATÓRIOS (CORRIGIDO PARA USAR O BANCO DE DADOS) ---
    public static class ReportGenerator
    {
        public static void GenerateCsvReport(string filePath, List<Recording> recordings)
        {
            try
            {
                var csvBuilder = new StringBuilder();
                csvBuilder.AppendLine("Data;Hora;Duracao;ID Radio;Tempo Marcador;Comentario");

                foreach (var recording in recordings)
                {
                    // Obtém os marcadores do banco de dados para esta gravação
                    var markers = DatabaseManager.GetMarkersForRecording(recording.Id);

                    if (markers.Count > 0)
                    {
                        foreach (var marker in markers)
                        {
                            string markerTime = marker.Position.ToString(@"mm\:ss");
                            string safeComment = $"\"{marker.Comment.Replace("\"", "\"\"")}\"";
                            csvBuilder.AppendLine($"{recording.CreationTime:yyyy-MM-dd};{recording.CreationTime:HH:mm:ss};{recording.Duration:mm\\:ss};{recording.RadioId};{markerTime};{safeComment}");
                        }
                    }
                    else
                    {
                        csvBuilder.AppendLine($"{recording.CreationTime:yyyy-MM-dd};{recording.CreationTime:HH:mm:ss};{recording.Duration:mm\\:ss};{recording.RadioId};;");
                    }
                }

                File.WriteAllText(filePath, csvBuilder.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{Localization.Get("report_error_message")}\n{ex.Message}", Localization.Get("report_error_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
