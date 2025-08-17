using System;
using System.Windows.Forms;

namespace GravadoRadio
{
    public partial class ActivationForm : Form
    {
        public ActivationForm()
        {
            InitializeComponent();
            // --- Configuração do Formulário ---
            this.Text = "Ativação do Software";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void activateButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(keyTextBox.Text))
            {
                MessageBox.Show("Por favor, insira uma chave de licença.", "Chave em Falta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tenta ativar usando o LicenseManager
            if (LicenseManager.Activate(keyTextBox.Text))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // --- CÓDIGO GERADO PELO DESIGNER (Exemplo) ---
        // Pode ser necessário ajustar com base nos seus controlos.
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.keyTextBox = new System.Windows.Forms.TextBox();
            this.activateButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chave de Ativação:";
            // 
            // keyTextBox
            // 
            this.keyTextBox.Location = new System.Drawing.Point(15, 45);
            this.keyTextBox.Name = "keyTextBox";
            this.keyTextBox.Size = new System.Drawing.Size(350, 23);
            this.keyTextBox.TabIndex = 1;
            // 
            // activateButton
            // 
            this.activateButton.Location = new System.Drawing.Point(260, 80);
            this.activateButton.Name = "activateButton";
            this.activateButton.Size = new System.Drawing.Size(105, 30);
            this.activateButton.TabIndex = 2;
            this.activateButton.Text = "Ativar";
            this.activateButton.UseVisualStyleBackColor = true;
            this.activateButton.Click += new System.EventHandler(this.activateButton_Click);
            // 
            // ActivationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 131);
            this.Controls.Add(this.activateButton);
            this.Controls.Add(this.keyTextBox);
            this.Controls.Add(this.label1);
            this.Name = "ActivationForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox keyTextBox;
        private System.Windows.Forms.Button activateButton;
    }
}
