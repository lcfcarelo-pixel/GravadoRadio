using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace GravadoRadio
{
    // --- MÓDULO 5: JANELA DE LOGIN (ATUALIZADA) ---
    public class LoginForm : Form
    {
        public User LoggedInUser { get; private set; }

        private TextBox usernameTextBox;
        private TextBox passwordTextBox;
        private Label usernameLabel;
        private Label passwordLabel;
        private Button loginButton;

        public LoginForm()
        {
            LoggedInUser = null;
            try
            {
                this.Icon = new Icon("radio.ico");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar o ícone: {ex.Message}");
            }

            SetupCustomComponents();
            UpdateUIText();
            ApplyTheme();
        }

        private void SetupCustomComponents()
        {
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.Size = new Size(400, 550);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            var logoPictureBox = new PictureBox { Location = new Point(75, 50), Size = new Size(250, 150), SizeMode = PictureBoxSizeMode.Zoom };
            try { logoPictureBox.Image = Image.FromFile("logo.png"); } catch { }

            usernameLabel = new Label { Location = new Point(50, 240), AutoSize = true, Font = new Font("Segoe UI", 10) };
            usernameTextBox = new TextBox { Location = new Point(50, 265), Size = new Size(280, 25), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

            passwordLabel = new Label { Location = new Point(50, 310), AutoSize = true, Font = new Font("Segoe UI", 10) };
            passwordTextBox = new TextBox { Location = new Point(50, 335), Size = new Size(280, 25), PasswordChar = '•', Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            passwordTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoginButton_Click(s, e); };

            loginButton = new Button { Location = new Point(50, 400), Size = new Size(280, 50), Font = new Font("Segoe UI", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;

            this.Controls.Add(logoPictureBox);
            this.Controls.Add(usernameLabel);
            this.Controls.Add(usernameTextBox);
            this.Controls.Add(passwordLabel);
            this.Controls.Add(passwordTextBox);
            this.Controls.Add(loginButton);
            this.ActiveControl = usernameTextBox;
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.Current.BackColor;
            usernameLabel.ForeColor = ThemeManager.Current.ForeColor;
            passwordLabel.ForeColor = ThemeManager.Current.ForeColor;
            usernameTextBox.BackColor = ThemeManager.Current.ControlBackColor;
            usernameTextBox.ForeColor = ThemeManager.Current.ForeColor;
            passwordTextBox.BackColor = ThemeManager.Current.ControlBackColor;
            passwordTextBox.ForeColor = ThemeManager.Current.ForeColor;
            loginButton.BackColor = ThemeManager.Current.AccentColor;
            loginButton.ForeColor = Color.White;
        }

        private void UpdateUIText()
        {
            this.Text = Localization.Get("login_title");
            usernameLabel.Text = Localization.Get("login_user");
            passwordLabel.Text = Localization.Get("login_password");
            loginButton.Text = Localization.Get("login_button");
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text;
            string password = passwordTextBox.Text;

            var users = UserManager.LoadUsers();
            if (users.ContainsKey(username) && UserManager.VerifyPassword(password, users[username].PasswordHash))
            {
                LoggedInUser = users[username];
                UserManager.LogActivity($"Utilizador '{username}' iniciou sessão.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(Localization.Get("login_error_message"), Localization.Get("login_error_title"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                UserManager.LogActivity($"Tentativa de login falhada para o utilizador '{username}'.");
            }
        }
    }
}
