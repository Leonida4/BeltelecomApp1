namespace BeltelecomApp
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelMain;
        private Label lblTitle;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;

        private TextBox txtLogin;
        private TextBox txtPassword;
        private TextBox txtPasswordConfirm;
        private TextBox txtFullName;
        private TextBox txtEmail;

        private Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMain = new Panel();
            this.lblTitle = new Label();

            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();

            this.txtLogin = new TextBox();
            this.txtPassword = new TextBox();
            this.txtPasswordConfirm = new TextBox();
            this.txtFullName = new TextBox();
            this.txtEmail = new TextBox();

            this.btnRegister = new Button();

            this.SuspendLayout();

            // === FORM ===
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Font = new Font("Segoe UI", 12F);
            this.ClientSize = new Size(520, 480);
            this.Text = "Регистрация";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 50);

            // === PANEL ===
            this.panelMain.BackColor = Color.FromArgb(80, 0, 160);
            this.panelMain.Location = new Point(30, 40);
            this.panelMain.Size = new Size(460, 400);
            this.panelMain.Padding = new Padding(20);

            // === TITLE ===
            this.lblTitle.Text = "Регистрация";
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(150, 10);

            // === LABELS ===
            this.label1.Text = "Логин:";
            this.label2.Text = "Пароль:";
            this.label3.Text = "Повтор пароля:";
            this.label4.Text = "ФИО:";
            this.label5.Text = "Email:";

            Label[] labels = { label1, label2, label3, label4, label5 };
            int y = 70;
            foreach (var lbl in labels)
            {
                lbl.ForeColor = Color.White;
                lbl.AutoSize = true;
                lbl.Location = new Point(40, y);
                y += 50;
            }

            // === TEXTBOXES ===
            this.txtLogin.Location = new Point(200, 65);
            this.txtPassword.Location = new Point(200, 115);
            this.txtPasswordConfirm.Location = new Point(200, 165);
            this.txtFullName.Location = new Point(200, 215);
            this.txtEmail.Location = new Point(200, 265);

            TextBox[] boxes = { txtLogin, txtPassword, txtPasswordConfirm, txtFullName, txtEmail };
            foreach (var box in boxes)
            {
                box.Size = new Size(220, 32);
            }

            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPasswordConfirm.UseSystemPasswordChar = true;

            // === BUTTON ===
            this.btnRegister.Text = "Зарегистрироваться";
            this.btnRegister.Location = new Point(140, 330);
            this.btnRegister.Size = new Size(180, 45);
            this.btnRegister.BackColor = Color.FromArgb(150, 0, 255);
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);

            // === ADD TO PANEL ===
            this.panelMain.Controls.Add(this.lblTitle);

            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.label2);
            this.panelMain.Controls.Add(this.label3);
            this.panelMain.Controls.Add(this.label4);
            this.panelMain.Controls.Add(this.label5);

            this.panelMain.Controls.Add(this.txtLogin);
            this.panelMain.Controls.Add(this.txtPassword);
            this.panelMain.Controls.Add(this.txtPasswordConfirm);
            this.panelMain.Controls.Add(this.txtFullName);
            this.panelMain.Controls.Add(this.txtEmail);

            this.panelMain.Controls.Add(this.btnRegister);

            // === ADD TO FORM ===
            this.Controls.Add(this.panelMain);

            this.ResumeLayout(false);
        }
    }
}
