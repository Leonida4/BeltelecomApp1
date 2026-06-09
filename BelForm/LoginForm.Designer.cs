using System.Drawing;
using System.Windows.Forms;

namespace BeltelecomApp
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelMain;
        private PictureBox picLogo;

        private Label lblTitle;
        private Label labelLogin;
        private Label labelPassword;
        private Label labelRole;

        private TextBox txtLogin;
        private TextBox txtPassword;
        private ComboBox cmbRole;

        private Button btnLogin;
        private Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            panelMain = new Panel();
            picLogo = new PictureBox();
            lblTitle = new Label();
            labelLogin = new Label();
            labelPassword = new Label();
            labelRole = new Label();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            cmbRole = new ComboBox();
            btnLogin = new Button();
            btnRegister = new Button();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(80, 0, 160);
            panelMain.Controls.Add(picLogo);
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(labelLogin);
            panelMain.Controls.Add(labelPassword);
            panelMain.Controls.Add(labelRole);
            panelMain.Controls.Add(txtLogin);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(cmbRole);
            panelMain.Controls.Add(btnLogin);
            panelMain.Controls.Add(btnRegister);
            panelMain.Location = new Point(30, 40);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(460, 440);
            panelMain.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(40, 23);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(124, 122);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click_1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(163, 66);
            lblTitle.MaximumSize = new Size(420, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(274, 74);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Система учёта услуг Белтелеком";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.ForeColor = Color.White;
            labelLogin.Location = new Point(40, 180);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(73, 28);
            labelLogin.TabIndex = 2;
            labelLogin.Text = "Логин:";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.ForeColor = Color.White;
            labelPassword.Location = new Point(40, 240);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(85, 28);
            labelPassword.TabIndex = 3;
            labelPassword.Text = "Пароль:";
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.ForeColor = Color.White;
            labelRole.Location = new Point(40, 300);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(60, 28);
            labelRole.TabIndex = 4;
            labelRole.Text = "Роль:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(180, 175);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(220, 34);
            txtLogin.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(180, 235);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(220, 34);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Location = new Point(180, 295);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(220, 36);
            cmbRole.TabIndex = 7;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(140, 0, 255);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(60, 360);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(150, 45);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(60, 60, 90);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(240, 360);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(150, 45);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "Регистрация";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(25, 25, 50);
            ClientSize = new Size(520, 520);
            Controls.Add(panelMain);
            Font = new Font("Segoe UI", 12F);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Вход в систему";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }
    }
}
