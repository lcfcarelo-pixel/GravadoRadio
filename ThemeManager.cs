using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;

namespace GravadoRadio
{
    // --- MÓDULO 3: GESTÃO DE TEMAS ---
    public static class ThemeManager
    {
        public static Theme Current { get; private set; } = new DarkTheme();

        public static void Initialize()
        {
            string themeName = LoadThemeSetting();
            SetTheme(themeName);
        }

        public static void SetTheme(string themeName)
        {
            Current = (themeName == "light") ? new LightTheme() : new DarkTheme();
            SaveThemeSetting(themeName);
        }

        private static void SaveThemeSetting(string themeName)
        {
            try
            {
                var config = File.Exists("config.json") ? JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText("config.json")) ?? new Dictionary<string, object>() : new Dictionary<string, object>();
                config["theme"] = themeName;
                File.WriteAllText("config.json", JsonConvert.SerializeObject(config, Formatting.Indented));
            }
            catch (Exception ex) { Debug.WriteLine($"Error saving theme setting: {ex.Message}"); }
        }

        private static string LoadThemeSetting()
        {
            try
            {
                if (File.Exists("config.json"))
                {
                    var config = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText("config.json"));
                    if (config != null && config.ContainsKey("theme") && config["theme"] != null)
                    {
                        return config["theme"].ToString();
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine($"Error loading theme setting: {ex.Message}"); }
            return "dark";
        }
    }

    public class Theme
    {
        public virtual Color BackColor { get; } = Color.FromArgb(45, 45, 48);
        public virtual Color ForeColor { get; } = Color.FromArgb(240, 240, 240);
        public virtual Color AccentColor { get; } = Color.FromArgb(197, 26, 27);
        public virtual Color MenuBackColor { get; } = Color.FromArgb(37, 37, 38);
        public virtual Color ControlBackColor { get; } = Color.FromArgb(60, 60, 63);
        public virtual Color GridHeaderBackColor { get; } = Color.FromArgb(30, 30, 30);
        public virtual Color ButtonHoverColor { get; } = Color.FromArgb(210, 40, 41);
    }

    public class DarkTheme : Theme { }
    public class LightTheme : Theme
    {
        public override Color BackColor => Color.FromArgb(245, 245, 245);
        public override Color ForeColor => Color.FromArgb(20, 20, 20);
        public override Color MenuBackColor => Color.FromArgb(225, 225, 225);
        public override Color ControlBackColor => Color.White;
        public override Color GridHeaderBackColor => Color.FromArgb(230, 230, 230);
        public override Color ButtonHoverColor => Color.FromArgb(180, 20, 21);
    }
}
