using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace GravadoRadio
{
    // --- MÓDULO 4: GESTÃO DE UTILIZADORES (ATUALIZADO COM PERMISSÕES) ---

    public class UserPermissions
    {
        public bool CanManageUsers { get; set; } = false;
        public bool CanChangeSettings { get; set; } = false;
        public bool CanExitApplication { get; set; } = true;
        public bool AutoStartRecording { get; set; } = false;
    }

    public class User
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public UserPermissions Permissions { get; set; }

        public User()
        {
            Username = string.Empty;
            PasswordHash = string.Empty;
            Permissions = new UserPermissions();
        }
    }

    public static class UserManager
    {
        private static readonly string usersFile = "users.json";

        public static void Initialize()
        {
            if (!File.Exists(usersFile))
            {
                var adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
                    Permissions = new UserPermissions
                    {
                        CanManageUsers = true,
                        CanChangeSettings = true,
                        CanExitApplication = true,
                        AutoStartRecording = false
                    }
                };

                var defaultUsers = new Dictionary<string, User>
                {
                    { "admin", adminUser }
                };
                SaveUsers(defaultUsers);
            }
        }

        public static Dictionary<string, User> LoadUsers()
        {
            try
            {
                if (File.Exists(usersFile))
                {
                    string json = File.ReadAllText(usersFile);
                    return JsonConvert.DeserializeObject<Dictionary<string, User>>(json) ?? new Dictionary<string, User>();
                }
            }
            catch { }
            return new Dictionary<string, User>();
        }

        public static void SaveUsers(Dictionary<string, User> users)
        {
            string json = JsonConvert.SerializeObject(users, Formatting.Indented);
            File.WriteAllText(usersFile, json);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            try { return BCrypt.Net.BCrypt.Verify(password, hash); }
            catch { return false; }
        }

        public static void LogActivity(string message)
        {
            try
            {
                string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}";
                File.AppendAllText("activity.log", logMessage);
            }
            catch { } // Ignora erros de log para não parar a aplicação
        }
    }
}
