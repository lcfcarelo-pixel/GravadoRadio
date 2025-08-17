using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace GravadoRadio
{
    // --- JANELA DE CONFIGURAÇÕES (ATUALIZADA) ---
    public class SettingsForm : Form
    {
        private ComboBox deviceComboBox;
        private NumericUpDown thresholdNumericUpDown;
        private NumericUpDown silenceDurationNumericUpDown;
        private ComboBox diskLimitComboBox;
        private CheckBox enableRecyclingCheckBox;
        private ComboBox radioServiceComboBox; // Novo controlo
        private Button saveButton;
        private Button cancelButton;

        public SettingsForm()
        {
            try
            {
                this.Icon = new Icon("radio.ico");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar o ícone: {ex.Message}");
            }

            SetupCustomComponents();
            ApplyTheme();
            LoadSettings();
            UpdateUIText();
        }

        private void SetupCustomComponents()
        {
            this.Text = "Configurações";
            this.Size = new Size(500, 450); // Altura aumentada
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), RowCount = 7, ColumnCount = 2 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var deviceLabel = new Label { Text = Localization.Get("label_device"), Anchor = AnchorStyles.Left, AutoSize = true };
            deviceComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };

            var sensitivityLabel = new Label { Text = Localization.Get("label_sensitivity"), Anchor = AnchorStyles.Left, AutoSize = true };
            thresholdNumericUpDown = new NumericUpDown { Minimum = 1, Maximum = 100, Width = 80 };

            var silenceLabel = new Label { Text = Localization.Get("label_silence"), Anchor = AnchorStyles.Left, AutoSize = true };
            silenceDurationNumericUpDown = new NumericUpDown { Minimum = 1, Maximum = 10, Width = 80 };

            var diskLimitLabel = new Label { Text = Localization.Get("label_disk_limit"), Anchor = AnchorStyles.Left, AutoSize = true };
            diskLimitComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            diskLimitComboBox.Items.AddRange(new object[] { "10 GB", "20 GB", "30 GB", "40 GB" });

            var enableRecyclingLabel = new Label { Text = Localization.Get("label_enable_recycling"), Anchor = AnchorStyles.Left, AutoSize = true };
            enableRecyclingCheckBox = new CheckBox { Text = "", AutoSize = true };

            var radioServiceLabel = new Label { Text = Localization.Get("label_radio_service_type"), Anchor = AnchorStyles.Left, AutoSize = true };
            radioServiceComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            radioServiceComboBox.Items.AddRange(new object[] { "Simulado", "Motorola", "Hytera" });


            mainLayout.Controls.Add(deviceLabel, 0, 0);
            mainLayout.Controls.Add(deviceComboBox, 1, 0);
            mainLayout.Controls.Add(sensitivityLabel, 0, 1);
            mainLayout.Controls.Add(thresholdNumericUpDown, 1, 1);
            mainLayout.Controls.Add(silenceLabel, 0, 2);
            mainLayout.Controls.Add(silenceDurationNumericUpDown, 1, 2);
            mainLayout.Controls.Add(diskLimitLabel, 0, 3);
            mainLayout.Controls.Add(diskLimitComboBox, 1, 3);
            mainLayout.Controls.Add(enableRecyclingLabel, 0, 4);
            mainLayout.Controls.Add(enableRecyclingCheckBox, 1, 4);
            mainLayout.Controls.Add(radioServiceLabel, 0, 5);
            mainLayout.Controls.Add(radioServiceComboBox, 1, 5);

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 10, 0, 0) };
            saveButton = new Button { Text = Localization.Get("button_save"), Size = new Size(120, 40) };
            cancelButton = new Button { Text = Localization.Get("button_cancel"), Size = new Size(120, 40) };
            buttonPanel.Controls.Add(saveButton);
            buttonPanel.Controls.Add(cancelButton);

            mainLayout.Controls.Add(buttonPanel, 0, 6);
            mainLayout.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(mainLayout);

            saveButton.Click += (s, e) => { SaveSettings(); this.DialogResult = DialogResult.OK; this.Close(); };
            cancelButton.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.Current.BackColor;
            this.ForeColor = ThemeManager.Current.ForeColor;
            foreach (Control c in this.Controls) { ApplyThemeToControl(c); }
        }

        private void ApplyThemeToControl(Control control)
        {
            control.BackColor = ThemeManager.Current.BackColor;
            control.ForeColor = ThemeManager.Current.ForeColor;

            if (control is TextBox tb || control is ComboBox cb || control is NumericUpDown nud)
            {
                control.BackColor = ThemeManager.Current.ControlBackColor;
                control.ForeColor = ThemeManager.Current.ForeColor;
            }
            else if (control is CheckBox chk) { }
            else if (control is Button btn)
            {
                btn.BackColor = ThemeManager.Current.AccentColor;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }

            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }

        private void UpdateUIText()
        {
            this.Text = Localization.Get("settings_title");
        }

        private void LoadSettings()
        {
            for (int i = 0; i < NAudio.Wave.WaveIn.DeviceCount; i++)
            {
                var deviceInfo = NAudio.Wave.WaveIn.GetCapabilities(i);
                deviceComboBox.Items.Add(deviceInfo.ProductName);
            }

            var settings = AppSettings.Load();
            if (deviceComboBox.Items.Count > 0)
            {
                deviceComboBox.SelectedIndex = Math.Min(Math.Max(0, settings.DeviceNumber), deviceComboBox.Items.Count - 1);
            }
            thresholdNumericUpDown.Value = settings.Threshold;
            silenceDurationNumericUpDown.Value = settings.SilenceDuration;
            diskLimitComboBox.SelectedIndex = settings.DiskSpaceLimitGB switch
            {
                10 => 0,
                20 => 1,
                30 => 2,
                40 => 3,
                _ => 0
            };
            enableRecyclingCheckBox.Checked = settings.EnableRecycling;
            radioServiceComboBox.SelectedItem = settings.RadioServiceType;
        }

        private void SaveSettings()
        {
            var settings = AppSettings.Load();
            settings.DeviceNumber = deviceComboBox.SelectedIndex;
            settings.Threshold = (int)thresholdNumericUpDown.Value;
            settings.SilenceDuration = (int)silenceDurationNumericUpDown.Value;
            settings.DiskSpaceLimitGB = (diskLimitComboBox.SelectedIndex + 1) * 10;
            settings.EnableRecycling = enableRecyclingCheckBox.Checked;
            settings.RadioServiceType = radioServiceComboBox.SelectedItem?.ToString() ?? "Simulado";
            AppSettings.Save(settings);
        }
    }

    public class AppSettings
    {
        public int DeviceNumber { get; set; } = 0;
        public int Threshold { get; set; } = 10;
        public int SilenceDuration { get; set; } = 2;
        public int DiskSpaceLimitGB { get; set; } = 10;
        public bool EnableRecycling { get; set; } = false;
        public DateTime LastWarningDismissedTime { get; set; } = DateTime.MinValue;
        public string RadioServiceType { get; set; } = "Simulado";

        private static readonly string settingsFile = "settings.json";

        public static void Save(AppSettings settings)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(settings, Newtonsoft.Json.Formatting.Indented);
            System.IO.File.WriteAllText(settingsFile, json);
        }

        public static AppSettings Load()
        {
            if (System.IO.File.Exists(settingsFile))
            {
                var json = System.IO.File.ReadAllText(settingsFile);
                return Newtonsoft.Json.JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
            }
            return new AppSettings();
        }
    }
}
