using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

namespace GravadoRadio
{
    public static class DatabaseManager
    {
        private static readonly string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "radio_recorder.db");

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Recordings (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FileName TEXT NOT NULL,
                        CreationTime TEXT NOT NULL,
                        Duration TEXT NOT NULL,
                        RadioId TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Markers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RecordingId INTEGER NOT NULL,
                        Position TEXT NOT NULL,
                        Comment TEXT,
                        FOREIGN KEY(RecordingId) REFERENCES Recordings(Id)
                    );
                ";
                command.ExecuteNonQuery();
            }
        }

        public static List<Recording> GetAllRecordings()
        {
            var recordings = new List<Recording>();
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, FileName, CreationTime, Duration, RadioId FROM Recordings ORDER BY CreationTime DESC";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        recordings.Add(new Recording
                        {
                            Id = reader.GetInt32(0),
                            FileName = reader.GetString(1),
                            CreationTime = reader.GetDateTime(2),
                            Duration = TimeSpan.Parse(reader.GetString(3)),
                            RadioId = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
                        });
                    }
                }
            }
            return recordings;
        }

        public static void AddRecording(Recording recording)
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Recordings (FileName, CreationTime, Duration, RadioId) VALUES ($fileName, $creationTime, $duration, $radioId)";
                command.Parameters.AddWithValue("$fileName", recording.FileName);
                command.Parameters.AddWithValue("$creationTime", recording.CreationTime);
                command.Parameters.AddWithValue("$duration", recording.Duration.ToString());
                command.Parameters.AddWithValue("$radioId", recording.RadioId ?? (object)DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        public static void DeleteRecording(int id)
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Recordings WHERE Id = $id";
                command.Parameters.AddWithValue("$id", id);
                command.ExecuteNonQuery();
            }
        }

        public static List<RecordingMarker> GetMarkersForRecording(int recordingId)
        {
            var markers = new List<RecordingMarker>();
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Position, Comment FROM Markers WHERE RecordingId = $recordingId ORDER BY Position";
                command.Parameters.AddWithValue("$recordingId", recordingId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        markers.Add(new RecordingMarker
                        {
                            Position = TimeSpan.Parse(reader.GetString(0)),
                            Comment = reader.GetString(1)
                        });
                    }
                }
            }
            return markers;
        }

        public static void AddMarker(int recordingId, RecordingMarker marker)
        {
            using (var connection = new SqliteConnection($"Data Source={dbPath}"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Markers (RecordingId, Position, Comment) VALUES ($recordingId, $position, $comment)";
                command.Parameters.AddWithValue("$recordingId", recordingId);
                command.Parameters.AddWithValue("$position", marker.Position.ToString());
                command.Parameters.AddWithValue("$comment", marker.Comment);
                command.ExecuteNonQuery();
            }
        }
    }
}