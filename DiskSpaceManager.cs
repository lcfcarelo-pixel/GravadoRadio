using System;
using System.IO;
using System.Linq;
using System.Diagnostics;

namespace GravadoRadio
{
    // --- MÓDULO NOVO: GESTOR DE ESPAÇO EM DISCO ---
    public static class DiskSpaceManager
    {
        public static readonly string RecordingsFolder = "gravacoes_csharp";

        /// <summary>
        /// Calcula o tamanho total, em bytes, de todos os ficheiros .wav na pasta de gravações.
        /// </summary>
        public static long GetCurrentUsageBytes()
        {
            try
            {
                Directory.CreateDirectory(RecordingsFolder);
                var directory = new DirectoryInfo(RecordingsFolder);
                return directory.GetFiles("*.wav").Sum(file => file.Length);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao calcular o uso do disco: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Verifica se o limite de espaço foi excedido e, se a reciclagem estiver ativa, apaga os ficheiros mais antigos.
        /// </summary>
        public static void CheckAndManageDiskSpace()
        {
            var settings = AppSettings.Load();
            if (!settings.EnableRecycling || settings.DiskSpaceLimitGB <= 0)
            {
                return; // Reciclagem desativada ou limite inválido.
            }

            long limitBytes = (long)settings.DiskSpaceLimitGB * 1024 * 1024 * 1024;
            long currentUsageBytes = GetCurrentUsageBytes();

            if (currentUsageBytes > limitBytes)
            {
                try
                {
                    var directory = new DirectoryInfo(RecordingsFolder);
                    var filesToDelete = directory.GetFiles("*.wav")
                                                 .OrderBy(f => f.CreationTime)
                                                 .ToList();

                    foreach (var file in filesToDelete)
                    {
                        if (currentUsageBytes <= limitBytes) break; // Sai do ciclo assim que o espaço for libertado.

                        long fileSize = file.Length;
                        file.Delete();
                        currentUsageBytes -= fileSize;
                        Debug.WriteLine($"Ficheiro reciclado: {file.Name}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Erro durante a reciclagem de ficheiros: {ex.Message}");
                }
            }
        }
    }
}
