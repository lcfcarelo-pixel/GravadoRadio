using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GravadoRadio
{
    // --- MÓDULO 6: JANELA DE GESTÃO DE UTILIZADORES (LAYOUT E ERRO CORRIGIDOS) ---
    public class UserManagementForm : Form
    {
        private ListBox userListBox;
        private TextBox newUserTextBox;
        private TextBox newPasswordTextBox;
        private string loggedInAdminUsername;
        private TabControl mainTabControl;
        private TextBox logTextBox;

        // --- Controlos da UI declarados como campos da classe ---
        private GroupBox listGroup, actionGroup, permissionsGroup;
        private Label newUserLabel, newPasswordLabel;
        private Button addButton, removeButton;

        // CheckBoxes para permissões
        private CheckBox chkCanManageUsers;
        private CheckBox chkCanChangeSettings;
        private CheckBox chkCanExit;
        private CheckBox chkAutoStart;

        public UserManagementForm(string adminUsername)
        {
            this.loggedInAdminUsername = adminUsername;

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
            LoadUserList();
            UpdateUIText();
            LoadActivityLog();
        }

        private void SetupCustomComponents()
        {
            this.Size = new Size(650, 550);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(600, 500);
            this.Font = new Font("Segoe UI", 9F);

            mainTabControl = new TabControl { Dock = DockStyle.Fill, Padding = new Point(10, 3) };
            var userManagementTab = new TabPage();
            var logTab = new TabPage();
            mainTabControl.TabPages.Add(userManagementTab);
            mainTabControl.TabPages.Add(logTab);
            this.Controls.Add(mainTabControl);

            // --- Separador de Gestão de Utilizadores ---
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), RowCount = 1, ColumnCount = 2 };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            userManagementTab.Controls.Add(mainLayout);

            listGroup = new GroupBox { Dock = DockStyle.Fill, Padding = new Padding(10) };
            userListBox = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            removeButton = new Button { Dock = DockStyle.Bottom, Height = 40 };
            removeButton.Click += RemoveUser_Click;
            listGroup.Controls.Add(userListBox);
            listGroup.Controls.Add(removeButton);
            mainLayout.Controls.Add(listGroup, 0, 0);

            actionGroup = new GroupBox { Dock = DockStyle.Fill, Padding = new Padding(10) };
            var actionLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            newUserLabel = new Label { Anchor = AnchorStyles.Left, AutoSize = true, TextAlign = ContentAlignment.MiddleCenter };
            newUserTextBox = new TextBox { Dock = DockStyle.Fill };
            newPasswordLabel = new Label { Anchor = AnchorStyles.Left, AutoSize = true, TextAlign = ContentAlignment.MiddleCenter };
            newPasswordTextBox = new TextBox { Dock = DockStyle.Fill, PasswordChar = '•' };

            permissionsGroup = new GroupBox { Dock = DockStyle.Fill };
            var permissionsLayout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10), WrapContents = false };
            chkCanManageUsers = new CheckBox { AutoSize = true };
            chkCanChangeSettings = new CheckBox { AutoSize = true };
            chkCanExit = new CheckBox { AutoSize = true };
            chkAutoStart = new CheckBox { AutoSize = true };
            permissionsLayout.Controls.Add(chkCanManageUsers);
            permissionsLayout.Controls.Add(chkCanChangeSettings);
            permissionsLayout.Controls.Add(chkCanExit);
            permissionsLayout.Controls.Add(chkAutoStart);
            permissionsGroup.Controls.Add(permissionsLayout);

            addButton = new Button { Dock = DockStyle.Fill };
            addButton.Click += AddUser_Click;

            actionLayout.Controls.Add(newUserLabel, 0, 0);
            actionLayout.Controls.Add(newUserTextBox, 1, 0);
            actionLayout.Controls.Add(newPasswordLabel, 0, 1);
            actionLayout.Controls.Add(newPasswordTextBox, 1, 1);
            actionLayout.Controls.Add(permissionsGroup, 0, 2);
            actionLayout.SetColumnSpan(permissionsGroup, 2);
            actionLayout.Controls.Add(addButton, 0, 3);
            actionLayout.SetColumnSpan(addButton, 2);
            actionGroup.Controls.Add(actionLayout);
            mainLayout.Controls.Add(actionGroup, 1, 0);

            // --- Separador de Registo de Atividades ---
            logTextBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
            logTab.Controls.Add(logTextBox);
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.Current.BackColor;
            this.ForeColor = ThemeManager.Current.ForeColor;
            foreach (Control c in this.Controls) { ApplyThemeToControl(c); }
        }

        private void ApplyThemeToControl(Control control)
        {
            if (control is TabControl tc)
            {
                foreach (TabPage tp in tc.TabPages)
                {
                    tp.BackColor = ThemeManager.Current.BackColor;
                    tp.ForeColor = ThemeManager.Current.ForeColor;
                }
            }

            control.BackColor = ThemeManager.Current.BackColor;
            control.ForeColor = ThemeManager.Current.ForeColor;

            if (control is GroupBox gb) { gb.ForeColor = ThemeManager.Current.ForeColor; }
            else if (control is TextBox tb) { tb.BackColor = ThemeManager.Current.ControlBackColor; tb.ForeColor = ThemeManager.Current.ForeColor; }
            else if (control is ListBox lb) { lb.BackColor = ThemeManager.Current.ControlBackColor; lb.ForeColor = ThemeManager.Current.ForeColor; }
            else if (control is Button btn)
            {
                btn.BackColor = ThemeManager.Current.AccentColor;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
            foreach (Control child in control.Controls) { ApplyThemeToControl(child); }
        }

        private void UpdateUIText()
        {
            this.Text = Localization.Get("user_management_title");
            mainTabControl.TabPages[0].Text = Localization.Get("tab_user_management");
            mainTabControl.TabPages[1].Text = Localization.Get("tab_activity_log");

            // --- CORREÇÃO: Acesso direto aos campos da classe ---
            listGroup.Text = Localization.Get("group_current_users");
            actionGroup.Text = Localization.Get("group_actions");
            permissionsGroup.Text = Localization.Get("group_permissions");
            newUserLabel.Text = Localization.Get("label_new_user");
            newPasswordLabel.Text = Localization.Get("label_new_password");
            addButton.Text = Localization.Get("button_add_user");
            removeButton.Text = Localization.Get("button_remove_user");

            chkCanManageUsers.Text = Localization.Get("permission_manage_users");
            chkCanChangeSettings.Text = Localization.Get("permission_change_settings");
            chkCanExit.Text = Localization.Get("permission_exit_app");
            chkAutoStart.Text = Localization.Get("permission_autostart");
        }

        private void LoadUserList()
        {
            userListBox.Items.Clear();
            var users = UserManager.LoadUsers();
            foreach (var user in users.Values)
            {
                if (user.Username != "admin") userListBox.Items.Add(user.Username);
            }
        }

        private void LoadActivityLog()
        {
            try
            {
                if (File.Exists("activity.log"))
                {
                    logTextBox.Text = File.ReadAllText("activity.log");
                    logTextBox.SelectionStart = logTextBox.Text.Length;
                    logTextBox.ScrollToCaret();
                }
            }
            catch { }
        }

        private void AddUser_Click(object sender, EventArgs e)
        {
            string newUser = newUserTextBox.Text;
            string newPass = newPasswordTextBox.Text;

            if (string.IsNullOrWhiteSpace(newUser) || string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show(Localization.Get("empty_fields_error"), "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var users = UserManager.LoadUsers();
            if (users.ContainsKey(newUser))
            {
                MessageBox.Show(string.Format(Localization.Get("user_exists_error"), newUser), "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = new User
            {
                Username = newUser,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPass),
                Permissions = new UserPermissions
                {
                    CanManageUsers = chkCanManageUsers.Checked,
                    CanChangeSettings = chkCanChangeSettings.Checked,
                    CanExitApplication = chkCanExit.Checked,
                    AutoStartRecording = chkAutoStart.Checked
                }
            };

            users.Add(newUser, user);
            UserManager.SaveUsers(users);
            UserManager.LogActivity($"Utilizador '{newUser}' adicionado por '{loggedInAdminUsername}'.");
            LoadUserList();
            LoadActivityLog();
            newUserTextBox.Clear();
            newPasswordTextBox.Clear();
        }

        private void RemoveUser_Click(object sender, EventArgs e)
        {
            if (userListBox.SelectedItem == null)
            {
                MessageBox.Show(Localization.Get("no_selection_error"), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string userToRemove = userListBox.SelectedItem.ToString() ?? "";
            if (MessageBox.Show(string.Format(Localization.Get("delete_confirm_message"), userToRemove), Localization.Get("delete_confirm_title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var users = UserManager.LoadUsers();
                users.Remove(userToRemove);
                UserManager.SaveUsers(users);
                UserManager.LogActivity($"Utilizador '{userToRemove}' removido por '{loggedInAdminUsername}'.");
                LoadUserList();
                LoadActivityLog();
            }
        }
    }
}
