using NAudio.Wave;
using NAudio.Gui;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace GravadoRadio
{
    // --- MÓDULO 8: JANELA PRINCIPAL (COM LAYOUT CORRIGIDO) ---
    public class MainForm : Form
    {
        private readonly Color COR_TOCANDO = Color.FromArgb(142, 68, 173);
        private readonly Color COR_AGUARDANDO = Color.FromArgb(39, 174, 96);
        private readonly Color COR_GRAVANDO = Color.FromArgb(197, 26, 27);

        private User loggedInUser;
        private IRadioService radioService;
        private WaveInEvent? waveIn;
        private WaveFileWriter? waveWriter;
        private WaveOutEvent? waveOut;
        private AudioFileReader? audioFileReader;
        private bool isMonitoring = false;
        private bool isRecordingToFile = false;
        private Stopwatch silenceStopwatch = new Stopwatch();
        private AppSettings currentSettings;
        private System.Windows.Forms.Timer diskCheckTimer;

        // --- Controlos da UI ---
        private Button monitorButton, stopButton, manageUsersButton, settingsButton;
        private Label statusLabel, statusValueLabel, diskUsageLabel;
        private ProgressBar volumeMeter, diskUsageProgressBar;
        private DataGridView recordingsGridView;
        private Button playButton, deleteButton, addMarkerButton, exportButton;
        private TextBox searchTextBox, commentTextBox;
        private MenuStrip menuStrip;
        private ToolTip toolTip;
        private Panel notificationPanel;
        private Label notificationLabel;
        private Button closeNotificationButton;
        private WaveViewer waveViewer;
        private ListView markerListView;

        public MainForm(User user)
        {
            this.loggedInUser = user;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.toolTip = new ToolTip();
            this.currentSettings = AppSettings.Load();
            this.radioService = RadioServiceFactory.Create(this.currentSettings);

            try
            {
                this.Icon = new Icon("radio.ico");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar o ícone: {ex.Message}");
                UserManager.LogActivity($"ERRO: Falha ao carregar o ícone da aplicação: {ex.Message}");
            }

            this.Shown += MainForm_Shown;

            SetupCustomLayout();
            ApplyPermissions();
            LoadRecordings();
            UpdateUIText();
            ApplyTheme();

            SetupDiskCheckTimer();

            if (WaveIn.DeviceCount == 0)
            {
                UpdateStatus(Localization.Get("status_no_device"), Color.Red);
                monitorButton.Enabled = false;
                settingsButton.Enabled = false;
                UserManager.LogActivity("AVISO: Nenhum dispositivo de gravação de áudio foi encontrado.");
            }
        }

        private void MainForm_Shown(object? sender, EventArgs e)
        {
            if (loggedInUser.Permissions.AutoStartRecording)
            {
                MonitorButton_Click(null, EventArgs.Empty);
            }
        }

        private void SetupDiskCheckTimer()
        {
            diskCheckTimer = new System.Windows.Forms.Timer();
            diskCheckTimer.Interval = 60000;
            diskCheckTimer.Tick += DiskCheckTimer_Tick;
            diskCheckTimer.Start();
            DiskCheckTimer_Tick(this, EventArgs.Empty);
        }

        private void DiskCheckTimer_Tick(object? sender, EventArgs e)
        {
            UpdateDiskUsageUI();
            CheckAndDisplayNotifications();
        }

        private void SetupCustomLayout()
        {
            this.Size = new Size(1280, 800);
            this.MinimumSize = new Size(1024, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            menuStrip = new MenuStrip();
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;

            // --- AJUSTE DE LAYOUT: Painel do Menu Esquerdo ---
            // Usa um FlowLayoutPanel para organizar os botões verticalmente com espaçamento.
            var menuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 70,
                Padding = new Padding(5),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            this.Controls.Add(menuPanel);

            monitorButton = CreateMenuButton("play.png", 0);
            stopButton = CreateMenuButton("stop.png", 1);
            stopButton.Enabled = false;
            settingsButton = CreateMenuButton("settings.png", 2);
            manageUsersButton = CreateMenuButton("users.png", 3);

            menuPanel.Controls.Add(monitorButton);
            menuPanel.Controls.Add(stopButton);
            menuPanel.Controls.Add(settingsButton);
            menuPanel.Controls.Add(manageUsersButton);

            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            this.Controls.Add(mainPanel);
            mainPanel.BringToFront();

            var outerLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            outerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            outerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.Controls.Add(outerLayout);

            notificationPanel = new Panel { Dock = DockStyle.Fill, Height = 30, Visible = false, Padding = new Padding(5) };
            notificationLabel = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            closeNotificationButton = new Button { Text = "X", Dock = DockStyle.Right, Width = 30, FlatStyle = FlatStyle.Flat };
            closeNotificationButton.FlatAppearance.BorderSize = 0;
            closeNotificationButton.Click += (s, e) => {
                notificationPanel.Visible = false;
                var settings = AppSettings.Load();
                settings.LastWarningDismissedTime = DateTime.Now;
                AppSettings.Save(settings);
            };
            notificationPanel.Controls.Add(notificationLabel);
            notificationPanel.Controls.Add(closeNotificationButton);
            outerLayout.Controls.Add(notificationPanel, 0, 1);

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            outerLayout.Controls.Add(mainLayout, 0, 0);

            var controlGroup = new GroupBox { Name = "controlGroup", Dock = DockStyle.Fill, Padding = new Padding(15) };
            mainLayout.Controls.Add(controlGroup, 0, 0);

            var controlLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 2 };
            controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // --- AJUSTE DE LAYOUT: Painel de Controle ---
            // Define alturas para as linhas para garantir espaçamento consistente.
            controlLayout.RowStyles.Clear();
            controlLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            controlLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            controlLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

            statusLabel = new Label { Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 0, 10, 0) };
            statusValueLabel = new Label { Font = new Font("Segoe UI", 10F), AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            volumeMeter = new ProgressBar { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            diskUsageLabel = new Label { Font = new Font("Segoe UI", 9F), AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(0, 0, 10, 0) };
            diskUsageProgressBar = new ProgressBar { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };

            controlLayout.Controls.Add(statusLabel, 0, 0);
            controlLayout.Controls.Add(statusValueLabel, 1, 0);
            controlLayout.Controls.Add(volumeMeter, 0, 1);
            controlLayout.SetColumnSpan(volumeMeter, 2);
            controlLayout.Controls.Add(diskUsageLabel, 0, 2);
            controlLayout.Controls.Add(diskUsageProgressBar, 1, 2);
            controlGroup.Controls.Add(controlLayout);

            var recordingsGroup = new GroupBox { Name = "recordingsGroup", Dock = DockStyle.Fill, Padding = new Padding(15) };
            mainLayout.Controls.Add(recordingsGroup, 0, 1);

            var recordingsSplitLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            recordingsSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            recordingsSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            recordingsGroup.Controls.Add(recordingsSplitLayout);

            var listLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3 };
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            recordingsSplitLayout.Controls.Add(listLayout, 0, 0);

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(0, 5, 0, 0) };
            var searchLabel = new Label { Name = "searchLabel", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 3, 5, 0) };
            searchTextBox = new TextBox { Width = 300, Font = new Font("Segoe UI", 9) };
            searchTextBox.TextChanged += (s, e) => LoadRecordings();
            exportButton = new Button { Size = new Size(150, 30), Margin = new Padding(10, 2, 0, 0) };
            exportButton.Click += ExportButton_Click;
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(exportButton);

            recordingsGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };
            recordingsGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            recordingsGridView.EnableHeadersVisualStyles = false;
            recordingsGridView.SelectionChanged += RecordingsGridView_SelectionChanged;
            recordingsGridView.CellFormatting += RecordingsGridView_CellFormatting;


            var actionButtonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 5, 0, 0) };
            playButton = new Button { Size = new Size(120, 40) };
            deleteButton = new Button { Size = new Size(120, 40) };
            actionButtonPanel.Controls.Add(playButton);
            actionButtonPanel.Controls.Add(deleteButton);

            listLayout.Controls.Add(searchPanel, 0, 0);
            listLayout.Controls.Add(recordingsGridView, 0, 1);
            listLayout.Controls.Add(actionButtonPanel, 0, 2);

            var detailsGroup = new GroupBox { Name = "detailsGroup", Dock = DockStyle.Fill, Padding = new Padding(10) };
            var detailsLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            waveViewer = new WaveViewer { Dock = DockStyle.Fill };
            detailsLayout.Controls.Add(waveViewer, 0, 0);

            var markersGroup = new GroupBox { Name = "markersGroup", Dock = DockStyle.Fill };
            var markersLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            markersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            markersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            markerListView = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true };
            markerListView.DoubleClick += MarkerListView_DoubleClick;

            var addMarkerPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
            addMarkerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            addMarkerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            addMarkerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            var commentLabel = new Label { Name = "commentLabel", AutoSize = true, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            commentTextBox = new TextBox { Dock = DockStyle.Fill };
            addMarkerButton = new Button { Dock = DockStyle.Fill, Enabled = false };
            addMarkerButton.Click += AddMarkerButton_Click;
            addMarkerPanel.Controls.Add(commentLabel, 0, 0);
            addMarkerPanel.Controls.Add(commentTextBox, 1, 0);
            addMarkerPanel.Controls.Add(addMarkerButton, 2, 0);

            markersLayout.Controls.Add(markerListView, 0, 0);
            markersLayout.Controls.Add(addMarkerPanel, 0, 1);
            markersGroup.Controls.Add(markersLayout);
            detailsLayout.Controls.Add(markersGroup, 0, 1);
            detailsGroup.Controls.Add(detailsLayout);
            recordingsSplitLayout.Controls.Add(detailsGroup, 1, 0);

            monitorButton.Click += MonitorButton_Click;
            stopButton.Click += StopButton_Click;
            settingsButton.Click += SettingsButton_Click;
            manageUsersButton.Click += (s, e) => { new UserManagementForm(this.loggedInUser.Username).ShowDialog(this); };
            playButton.Click += PlayButton_Click;
            deleteButton.Click += DeleteButton_Click;
            recordingsGridView.DoubleClick += PlayButton_Click;
            this.FormClosing += Form1_FormClosing;
        }

        private void ExportButton_Click(object? sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = $"Relatorio_Gravacoes_{DateTime.Now:yyyy-MM-dd}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var recordings = recordingsGridView.Rows.Cast<DataGridViewRow>()
                                        .Select(row => row.DataBoundItem as Recording)
                                        .Where(rec => rec != null)
                                        .ToList();
                    ReportGenerator.GenerateCsvReport(sfd.FileName, recordings);
                    MessageBox.Show(string.Format(Localization.Get("report_success_message"), sfd.FileName),
                                    Localization.Get("report_success_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                    UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' exportou um relatório para '{sfd.FileName}'.");
                }
            }
        }

        private void RecordingsGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (recordingsGridView.SelectedRows.Count == 0 || recordingsGridView.SelectedRows[0].DataBoundItem as Recording == null)
            {
                waveViewer.WaveStream?.Dispose();
                waveViewer.WaveStream = null;
                markerListView.Items.Clear();
                return;
            }

            try
            {
                var selectedRecording = (Recording)recordingsGridView.SelectedRows[0].DataBoundItem;
                string filePath = Path.Combine(DiskSpaceManager.RecordingsFolder, selectedRecording.FileName);

                waveViewer.WaveStream?.Dispose();
                waveViewer.WaveStream = new WaveFileReader(filePath);

                DisplayMarkers(selectedRecording.Id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar forma de onda ou metadados: {ex.Message}");
                UserManager.LogActivity($"ERRO: Falha ao carregar a forma de onda para '{recordingsGridView.SelectedRows[0].DataBoundItem}': {ex.Message}");
                waveViewer.WaveStream = null;
                markerListView.Items.Clear();
            }
        }

        private void DisplayMarkers(int recordingId)
        {
            markerListView.Items.Clear();
            var markers = DatabaseManager.GetMarkersForRecording(recordingId);
            foreach (var marker in markers)
            {
                var item = new ListViewItem(marker.Position.ToString(@"mm\:ss"));
                item.SubItems.Add(marker.Comment);
                item.Tag = marker;
                markerListView.Items.Add(item);
            }
        }

        private void AddMarkerButton_Click(object? sender, EventArgs e)
        {
            if (audioFileReader == null || string.IsNullOrWhiteSpace(commentTextBox.Text) || recordingsGridView.SelectedRows.Count == 0) return;

            var selectedRecording = (Recording)recordingsGridView.SelectedRows[0].DataBoundItem;
            var newMarker = new RecordingMarker
            {
                Position = audioFileReader.CurrentTime,
                Comment = commentTextBox.Text
            };

            DatabaseManager.AddMarker(selectedRecording.Id, newMarker);
            DisplayMarkers(selectedRecording.Id);

            UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' adicionou um marcador em {newMarker.Position} na gravação '{selectedRecording.FileName}'.");

            commentTextBox.Clear();
        }

        private void MarkerListView_DoubleClick(object? sender, EventArgs e)
        {
            if (markerListView.SelectedItems.Count > 0 && audioFileReader != null)
            {
                var marker = (RecordingMarker)markerListView.SelectedItems[0].Tag;
                audioFileReader.CurrentTime = marker.Position;
            }
        }

        private void ApplyPermissions()
        {
            settingsButton.Visible = loggedInUser.Permissions.CanChangeSettings;
            manageUsersButton.Visible = loggedInUser.Permissions.CanManageUsers;

            var fileMenu = menuStrip.Items.OfType<ToolStripMenuItem>().FirstOrDefault(i => i.Name == "fileMenu");
            if (fileMenu != null)
            {
                var exitItem = fileMenu.DropDownItems.OfType<ToolStripMenuItem>().FirstOrDefault(i => i.Name == "exitMenuItem");
                if (exitItem != null)
                {
                    exitItem.Enabled = loggedInUser.Permissions.CanExitApplication;
                }
            }
        }

        private void SettingsButton_Click(object? sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm())
            {
                if (settingsForm.ShowDialog(this) == DialogResult.OK)
                {
                    this.currentSettings = AppSettings.Load();
                    this.radioService = RadioServiceFactory.Create(this.currentSettings);
                    UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' alterou as configurações.");
                    MessageBox.Show(Localization.Get("settings_saved_message"), Localization.Get("settings_saved_title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateDiskUsageUI();
                    CheckAndDisplayNotifications();
                }
            }
        }

        // --- AJUSTE DE LAYOUT: Método de Criação de Botão ---
        // Remove a posição fixa e adiciona margem para o FlowLayoutPanel gerir.
        private Button CreateMenuButton(string imageName, int position)
        {
            var button = new Button
            {
                Size = new Size(50, 50),
                Margin = new Padding(0, 0, 0, 5),
                FlatStyle = FlatStyle.Flat,
                ImageAlign = ContentAlignment.MiddleCenter,
                Name = "menuButton" + position
            };
            button.FlatAppearance.BorderSize = 0;

            try
            {
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imageName);
                if (File.Exists(imagePath))
                {
                    Image originalImage = Image.FromFile(imagePath);
                    Bitmap resizedImage = new Bitmap(originalImage, new Size(32, 32));
                    button.Image = resizedImage;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar ou redimensionar a imagem '{imageName}': {ex.Message}");
            }

            button.MouseEnter += (s, e) => button.BackColor = ThemeManager.Current.ButtonHoverColor;
            button.MouseLeave += (s, e) => button.BackColor = ThemeManager.Current.MenuBackColor;

            return button;
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.Current.BackColor;
            this.ForeColor = ThemeManager.Current.ForeColor;

            foreach (Control c in this.Controls)
            {
                if (c is Panel menuPanel && menuPanel.Dock == DockStyle.Left)
                {
                    menuPanel.BackColor = ThemeManager.Current.MenuBackColor;
                    foreach (Button btn in menuPanel.Controls.OfType<Button>())
                    {
                        btn.BackColor = ThemeManager.Current.MenuBackColor;
                    }
                }
                else
                {
                    ApplyThemeToControl(c);
                }
            }

            notificationPanel.BackColor = Color.FromArgb(243, 156, 18);
            notificationLabel.ForeColor = Color.White;
            closeNotificationButton.ForeColor = Color.White;
            closeNotificationButton.BackColor = Color.Transparent;
        }

        private void ApplyThemeToControl(Control control)
        {
            control.BackColor = ThemeManager.Current.BackColor;
            control.ForeColor = ThemeManager.Current.ForeColor;

            if (control is GroupBox gb) { gb.ForeColor = ThemeManager.Current.ForeColor; }
            else if (control is TextBox tb || control is ComboBox cb || control is NumericUpDown nud)
            {
                control.BackColor = ThemeManager.Current.ControlBackColor;
                control.ForeColor = ThemeManager.Current.ForeColor;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = ThemeManager.Current.ControlBackColor;
                dgv.GridColor = ThemeManager.Current.BackColor;
                dgv.DefaultCellStyle.BackColor = ThemeManager.Current.ControlBackColor;
                dgv.DefaultCellStyle.ForeColor = ThemeManager.Current.ForeColor;
                dgv.DefaultCellStyle.SelectionBackColor = ThemeManager.Current.AccentColor;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = ThemeManager.Current.GridHeaderBackColor;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = ThemeManager.Current.ForeColor;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                dgv.ColumnHeadersHeight = 40;
                dgv.RowTemplate.Height = 30;
            }
            else if (control is Button btn && !btn.Name.StartsWith("menuButton"))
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
            this.Text = String.Format(Localization.Get("main_title"), this.loggedInUser.Username);

            menuStrip.Items.Clear();
            var fileMenu = new ToolStripMenuItem(Localization.Get("menu_file")) { Name = "fileMenu" };
            var themeMenu = new ToolStripMenuItem(Localization.Get("menu_theme"));
            var darkThemeItem = new ToolStripMenuItem(Localization.Get("theme_dark"), null, (s, e) => { ThemeManager.SetTheme("dark"); ApplyTheme(); });
            var lightThemeItem = new ToolStripMenuItem(Localization.Get("theme_light"), null, (s, e) => { ThemeManager.SetTheme("light"); ApplyTheme(); });
            themeMenu.DropDownItems.Add(darkThemeItem); themeMenu.DropDownItems.Add(lightThemeItem);
            var langMenu = new ToolStripMenuItem(Localization.Get("menu_language"));
            var ptMenuItem = new ToolStripMenuItem("Português (Brasil)", null, (s, e) => { Localization.SetLanguage("pt-BR"); UpdateUIText(); });
            var enMenuItem = new ToolStripMenuItem("English", null, (s, e) => { Localization.SetLanguage("en-US"); UpdateUIText(); });
            langMenu.DropDownItems.Add(ptMenuItem); langMenu.DropDownItems.Add(enMenuItem);
            var exitMenuItem = new ToolStripMenuItem(Localization.Get("menu_exit"), null, (s, e) => this.Close()) { Name = "exitMenuItem" };
            fileMenu.DropDownItems.Add(themeMenu);
            fileMenu.DropDownItems.Add(langMenu);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(exitMenuItem);
            var helpMenu = new ToolStripMenuItem(Localization.Get("menu_help"));
            helpMenu.DropDownItems.Add(new ToolStripMenuItem(Localization.Get("menu_about"), null, (s, e) => MessageBox.Show(Localization.Get("about_message"), Localization.Get("menu_about"))));
            menuStrip.Items.Add(fileMenu); menuStrip.Items.Add(helpMenu);
            var updateMenuItem = new ToolStripMenuItem("Verificar Atualizações", null, async (s, e) => await UpdateManager.CheckForUpdates());
            helpMenu.DropDownItems.Add(updateMenuItem);
            helpMenu.DropDownItems.Add(new ToolStripSeparator());
            helpMenu.DropDownItems.Add(new ToolStripMenuItem(Localization.Get("menu_about"), null, (s, e) => MessageBox.Show(Localization.Get("about_message"), Localization.Get("menu_about"))));

            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(helpMenu);

            (this.Controls.Find("controlGroup", true).FirstOrDefault() as GroupBox)!.Text = Localization.Get("group_control_panel");
            statusLabel.Text = Localization.Get("label_status");
            diskUsageLabel.Text = Localization.Get("label_disk_usage");
            (this.Controls.Find("detailsGroup", true).FirstOrDefault() as GroupBox)!.Text = Localization.Get("group_recording_details");
            (this.Controls.Find("markersGroup", true).FirstOrDefault() as GroupBox)!.Text = Localization.Get("group_markers");
            (this.Controls.Find("commentLabel", true).FirstOrDefault() as Label)!.Text = Localization.Get("label_comment");
            addMarkerButton.Text = Localization.Get("button_add_marker");
            exportButton.Text = Localization.Get("button_export_report");


            toolTip.SetToolTip(monitorButton, Localization.Get("tooltip_start"));
            toolTip.SetToolTip(stopButton, Localization.Get("tooltip_stop"));
            toolTip.SetToolTip(settingsButton, Localization.Get("tooltip_settings"));
            toolTip.SetToolTip(manageUsersButton, Localization.Get("tooltip_manage_users"));

            (this.Controls.Find("recordingsGroup", true).FirstOrDefault() as GroupBox)!.Text = Localization.Get("group_recordings");
            (this.Controls.Find("searchLabel", true).FirstOrDefault() as Label)!.Text = Localization.Get("label_search");
            playButton.Text = Localization.Get("button_play");
            deleteButton.Text = Localization.Get("button_delete");

            markerListView.Columns.Clear();
            markerListView.Columns.Add(Localization.Get("col_marker_time"), 80);
            markerListView.Columns.Add(Localization.Get("col_marker_comment"), -2);

            if (!isMonitoring) UpdateStatus(Localization.Get("status_ready"), ThemeManager.Current.ForeColor);

            ApplyPermissions();
        }

        private void UpdateDiskUsageUI()
        {
            long currentUsageBytes = DiskSpaceManager.GetCurrentUsageBytes();
            long limitBytes = (long)currentSettings.DiskSpaceLimitGB * 1024 * 1024 * 1024;

            double currentUsageGB = (double)currentUsageBytes / (1024 * 1024 * 1024);

            diskUsageLabel.Text = $"{Localization.Get("label_disk_usage")} {currentUsageGB:F2} GB / {currentSettings.DiskSpaceLimitGB} GB";

            if (limitBytes > 0)
            {
                int percentage = (int)((double)currentUsageBytes / limitBytes * 100);
                diskUsageProgressBar.Value = Math.Min(100, percentage);
            }
            else
            {
                diskUsageProgressBar.Value = 0;
            }
        }

        private void CheckAndDisplayNotifications()
        {
            long currentUsageBytes = DiskSpaceManager.GetCurrentUsageBytes();
            long limitBytes = (long)currentSettings.DiskSpaceLimitGB * 1024 * 1024 * 1024;
            double usagePercentage = limitBytes > 0 ? (double)currentUsageBytes / limitBytes * 100 : 0;

            if (!currentSettings.EnableRecycling && usagePercentage >= 90)
            {
                if (DateTime.Now - currentSettings.LastWarningDismissedTime > TimeSpan.FromHours(24))
                {
                    notificationLabel.Text = Localization.Get("notification_disk_warning");
                    notificationPanel.BackColor = Color.FromArgb(231, 76, 60);
                    notificationPanel.Visible = true;
                    closeNotificationButton.Visible = true;
                }
            }
            else if (currentSettings.EnableRecycling)
            {
                notificationLabel.Text = Localization.Get("notification_recycling_active");
                notificationPanel.BackColor = Color.FromArgb(46, 204, 113);
                notificationPanel.Visible = true;
                closeNotificationButton.Visible = false;
            }
            else
            {
                notificationPanel.Visible = false;
            }
        }

        private void LoadRecordings()
        {
            string searchTerm = searchTextBox.Text.ToLower();
            var allRecordings = DatabaseManager.GetAllRecordings();

            var filteredRecordings = allRecordings
                .Where(r => string.IsNullOrEmpty(searchTerm) ||
                            r.FileName.ToLower().Contains(searchTerm) ||
                            r.RadioId.ToLower().Contains(searchTerm))
                .ToList();

            recordingsGridView.DataSource = null;
            recordingsGridView.Columns.Clear();
            recordingsGridView.DataSource = filteredRecordings;

            if (recordingsGridView.Columns.Count > 0)
            {
                if (recordingsGridView.Columns.Contains("Id"))
                    recordingsGridView.Columns["Id"].Visible = false;

                if (recordingsGridView.Columns.Contains("FileName"))
                    recordingsGridView.Columns["FileName"].Visible = false;

                if (recordingsGridView.Columns.Contains("Markers"))
                    recordingsGridView.Columns["Markers"].Visible = false;

                if (recordingsGridView.Columns.Contains("CreationTime"))
                {
                    recordingsGridView.Columns["CreationTime"].HeaderText = Localization.Get("col_date");
                    recordingsGridView.Columns["CreationTime"].DefaultCellStyle.Format = "yyyy-MM-dd";
                    recordingsGridView.Columns["CreationTime"].DisplayIndex = 0;
                }

                var timeColumn = new DataGridViewTextBoxColumn { HeaderText = Localization.Get("col_time"), Name = "TimeColumn" };
                recordingsGridView.Columns.Add(timeColumn);
                recordingsGridView.Columns["TimeColumn"].DisplayIndex = 1;

                if (recordingsGridView.Columns.Contains("Duration"))
                {
                    recordingsGridView.Columns["Duration"].HeaderText = Localization.Get("col_duration");
                    recordingsGridView.Columns["Duration"].DefaultCellStyle.Format = @"mm\:ss";
                    recordingsGridView.Columns["Duration"].DisplayIndex = 2;
                }

                if (recordingsGridView.Columns.Contains("RadioId"))
                {
                    recordingsGridView.Columns["RadioId"].HeaderText = Localization.Get("col_radio_id");
                    recordingsGridView.Columns["RadioId"].DisplayIndex = 3;
                }
            }
        }

        private void RecordingsGridView_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (recordingsGridView.Columns.Contains("TimeColumn") && e.ColumnIndex == recordingsGridView.Columns["TimeColumn"]?.Index && e.RowIndex >= 0)
            {
                var recording = recordingsGridView.Rows[e.RowIndex].DataBoundItem as Recording;
                if (recording != null)
                {
                    e.Value = recording.CreationTime.ToString("HH:mm:ss");
                }
            }
        }

        private void MonitorButton_Click(object? sender, EventArgs e)
        {
            if (isMonitoring) return;
            if (WaveIn.DeviceCount == 0) { MessageBox.Show(Localization.Get("status_no_device"), "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            try
            {
                isMonitoring = true;
                waveIn = new WaveInEvent { DeviceNumber = currentSettings.DeviceNumber, WaveFormat = new WaveFormat(44100, 1) };
                waveIn.DataAvailable += WaveIn_DataAvailable;
                waveIn.StartRecording();
                UpdateStatus(Localization.Get("status_waiting"), COR_AGUARDANDO);
                SetUIState(monitoring: true);

                UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' iniciou o monitoramento no dispositivo {currentSettings.DeviceNumber}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao iniciar: {ex.Message}", "Erro");
                isMonitoring = false;
                UserManager.LogActivity($"ERRO: Falha ao iniciar o monitoramento para o utilizador '{loggedInUser.Username}': {ex.Message}");
            }
        }

        private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
        {
            if (!isMonitoring) return;
            float maxSample = 0;
            for (int index = 0; index < e.BytesRecorded; index += 2)
            {
                short sample = (short)((e.Buffer[index + 1] << 8) | e.Buffer[index]);
                maxSample = Math.Max(maxSample, Math.Abs(sample / 32768f));
            }
            int volumePercentage = (int)(maxSample * 100);
            this.Invoke((MethodInvoker)delegate { volumeMeter.Value = Math.Min(100, volumePercentage); });

            bool isSoundDetected = volumePercentage > currentSettings.Threshold;
            if (isSoundDetected)
            {
                if (!isRecordingToFile) StartRecordingToFile();
                silenceStopwatch.Restart();
            }
            else if (isRecordingToFile)
            {
                if (silenceStopwatch.Elapsed.TotalSeconds > currentSettings.SilenceDuration) StopRecordingToFile();
            }
            if (isRecordingToFile && waveWriter != null) { waveWriter.Write(e.Buffer, 0, e.BytesRecorded); }
        }

        private void StopRecordingToFile()
        {
            isRecordingToFile = false;
            string outputPath = waveWriter!.Filename;
            waveWriter?.Dispose();
            waveWriter = null;
            silenceStopwatch.Stop();
            silenceStopwatch.Reset();

            try
            {
                using (var reader = new AudioFileReader(outputPath))
                {
                    var newRecording = new Recording
                    {
                        FileName = Path.GetFileName(outputPath),
                        CreationTime = File.GetCreationTime(outputPath),
                        Duration = reader.TotalTime,
                        RadioId = radioService.GetCurrentTransmittingRadioId()
                    };
                    DatabaseManager.AddRecording(newRecording);
                    UserManager.LogActivity($"Gravação '{newRecording.FileName}' salva com sucesso.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao adicionar gravação ao DB: {ex.Message}");
                UserManager.LogActivity($"ERRO: Falha ao adicionar a gravação '{Path.GetFileName(outputPath)}' à base de dados: {ex.Message}");
            }

            DiskSpaceManager.CheckAndManageDiskSpace();

            this.Invoke((MethodInvoker)delegate {
                UpdateStatus(Localization.Get("status_saved"), COR_AGUARDANDO);
                LoadRecordings();
                UpdateDiskUsageUI();
                CheckAndDisplayNotifications();
            });
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            if (recordingsGridView.SelectedRows.Count == 0 || recordingsGridView.SelectedRows[0].DataBoundItem as Recording == null) return;
            var selectedRecording = (Recording)recordingsGridView.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show(String.Format(Localization.Get("delete_confirm_message"), selectedRecording.FileName), Localization.Get("delete_confirm_title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DisposePlayback();
                    string filePath = Path.Combine(DiskSpaceManager.RecordingsFolder, selectedRecording.FileName);
                    File.Delete(filePath);
                    DatabaseManager.DeleteRecording(selectedRecording.Id);
                    LoadRecordings();
                    UpdateDiskUsageUI();
                    CheckAndDisplayNotifications();
                    UpdateStatus(Localization.Get("delete_success"), ThemeManager.Current.ForeColor);
                    UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' apagou a gravação '{selectedRecording.FileName}'.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não foi possível apagar o ficheiro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UserManager.LogActivity($"ERRO: Falha ao apagar a gravação '{selectedRecording.FileName}' por '{loggedInUser.Username}': {ex.Message}");
                }
            }
        }

        private void PlayButton_Click(object? sender, EventArgs e)
        {
            if (recordingsGridView.SelectedRows.Count == 0 || recordingsGridView.SelectedRows[0].DataBoundItem as Recording == null) return;
            DisposePlayback();
            try
            {
                var selectedRecording = (Recording)recordingsGridView.SelectedRows[0].DataBoundItem;
                string filePath = Path.Combine(DiskSpaceManager.RecordingsFolder, selectedRecording.FileName);
                audioFileReader = new AudioFileReader(filePath);
                waveOut = new WaveOutEvent();
                waveOut.PlaybackStopped += OnPlaybackStopped;
                waveOut.Init(audioFileReader);
                waveOut.Play();
                UpdateStatus(String.Format(Localization.Get("status_playing"), selectedRecording.FileName), COR_TOCANDO);
                SetUIStateWhilePlayback(true);
                UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' reproduziu a gravação '{selectedRecording.FileName}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível tocar o ficheiro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DisposePlayback();
                UserManager.LogActivity($"ERRO: Falha ao reproduzir a gravação: {ex.Message}");
            }
        }

        private void OnPlaybackStopped(object? sender, StoppedEventArgs args)
        {
            DisposePlayback();
            this.Invoke((MethodInvoker)delegate { UpdateStatus(Localization.Get("status_ready"), ThemeManager.Current.ForeColor); SetUIStateWhilePlayback(false); });
        }

        private void DisposePlayback()
        {
            waveOut?.Stop(); waveOut?.Dispose(); waveOut = null;
            audioFileReader?.Dispose(); audioFileReader = null;
            addMarkerButton.Enabled = false;
        }

        private void StopButton_Click(object? sender, EventArgs e)
        {
            UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' parou o monitoramento.");
            StopMonitoring();
        }

        private void StartRecordingToFile()
        {
            isRecordingToFile = true;
            this.Invoke((MethodInvoker)delegate { UpdateStatus(Localization.Get("status_recording"), COR_GRAVANDO); });

            string? radioId = radioService.GetCurrentTransmittingRadioId();
            string radioIdPart = string.IsNullOrEmpty(radioId) ? "ID-NAO-IDENTIFICADO" : radioId;

            Directory.CreateDirectory(DiskSpaceManager.RecordingsFolder);
            string outputFileName = $"REC_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_{radioIdPart}.wav";
            string outputPath = Path.Combine(DiskSpaceManager.RecordingsFolder, outputFileName);
            if (waveIn != null)
            {
                waveWriter = new WaveFileWriter(outputPath, waveIn.WaveFormat);
                UserManager.LogActivity($"Iniciada a gravação para o ficheiro '{outputFileName}'.");
            }
        }

        private void StopMonitoring()
        {
            if (!isMonitoring) return;
            isMonitoring = false;
            waveIn?.StopRecording(); waveIn?.Dispose(); waveIn = null;
            if (isRecordingToFile) StopRecordingToFile();
            UpdateStatus(Localization.Get("status_stopped"), ThemeManager.Current.ForeColor);
            if (volumeMeter != null) volumeMeter.Value = 0;
            SetUIState(monitoring: false);
        }

        private void UpdateStatus(string message, Color color)
        {
            if (statusValueLabel != null)
            {
                statusValueLabel.Text = message; statusValueLabel.ForeColor = color;
            }
        }

        private void SetUIState(bool monitoring)
        {
            monitorButton.Enabled = !monitoring;
            stopButton.Enabled = monitoring;
            if (loggedInUser.Permissions.CanChangeSettings) settingsButton.Enabled = !monitoring;
            SetUIStateWhilePlayback(false);
        }

        private void SetUIStateWhilePlayback(bool isPlaying)
        {
            playButton.Enabled = !isPlaying;
            deleteButton.Enabled = !isPlaying;
            recordingsGridView.Enabled = !isPlaying;
            addMarkerButton.Enabled = isPlaying;
            if (!isMonitoring)
            {
                monitorButton.Enabled = !isPlaying;
                if (loggedInUser.Permissions.CanChangeSettings) settingsButton.Enabled = !isPlaying;
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!loggedInUser.Permissions.CanExitApplication)
            {
                UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' tentou fechar a aplicação sem permissão.");
                e.Cancel = true;
            }
            else
            {
                UserManager.LogActivity($"Utilizador '{loggedInUser.Username}' fechou a janela principal.");
                StopMonitoring();
                DisposePlayback();
            }
        }
    }
}
