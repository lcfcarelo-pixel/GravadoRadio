using System;
using System.Collections.Generic;

namespace GravadoRadio
{
    // --- MÓDULO NOVO: MODELO DE DADOS DA GRAVAÇÃO ---

    public class Recording
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public DateTime CreationTime { get; set; }
        public TimeSpan Duration { get; set; }
        public string RadioId { get; set; }
        public List<RecordingMarker> Markers { get; set; }

        public Recording()
        {
            FileName = string.Empty;
            RadioId = string.Empty;
            Markers = new List<RecordingMarker>();
        }
    }

    public class RecordingMarker
    {
        public TimeSpan Position { get; set; }
        public string Comment { get; set; }

        public RecordingMarker()
        {
            Comment = string.Empty;
        }
    }
}
