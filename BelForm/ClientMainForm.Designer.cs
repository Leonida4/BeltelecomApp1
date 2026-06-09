using System.Drawing;
using System.Windows.Forms;

namespace BeltelecomApp
{
    partial class ClientMainForm
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox picProfile;
        private Label lblName;
        private Label lblBalance;
        private DataGridView dgvMyServices;

        private Button btnCatalog;
        private Button btnTopUp;
        private Button btnChangePhoto;
        private Button btnLogout;

        private Button btnEnableService;
        private Button btnDisableService;
        private Button btnHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picProfile = new PictureBox();
            lblName = new Label();
            lblBalance = new Label();
            dgvMyServices = new DataGridView();
            btnCatalog = new Button();
            btnTopUp = new Button();
            btnChangePhoto = new Button();
            btnLogout = new Button();
            btnEnableService = new Button();
            btnDisableService = new Button();
            btnHistory = new Button();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyServices).BeginInit();
            SuspendLayout();
            // 
            // picProfile
            // 
            picProfile.Location = new Point(20, 20);
            picProfile.Name = "picProfile";
            picProfile.Size = new Size(120, 120);
            picProfile.TabIndex = 0;
            picProfile.TabStop = false;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblName.Location = new Point(160, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(300, 25);
            lblName.TabIndex = 1;
            // 
            // lblBalance
            // 
            lblBalance.Location = new Point(160, 70);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(300, 25);
            lblBalance.TabIndex = 2;
            // 
            // dgvMyServices
            // 
            dgvMyServices.ColumnHeadersHeight = 29;
            dgvMyServices.Location = new Point(20, 160);
            dgvMyServices.Name = "dgvMyServices";
            dgvMyServices.RowHeadersWidth = 51;
            dgvMyServices.Size = new Size(540, 200);
            dgvMyServices.TabIndex = 3;
            // 
            // btnCatalog
            // 
            btnCatalog.Location = new Point(20, 380);
            btnCatalog.Name = "btnCatalog";
            btnCatalog.Size = new Size(150, 35);
            btnCatalog.TabIndex = 4;
            btnCatalog.Text = "Каталог услуг";
            btnCatalog.Click += btnCatalog_Click;
            // 
            // btnTopUp
            // 
            btnTopUp.Location = new Point(190, 380);
            btnTopUp.Name = "btnTopUp";
            btnTopUp.Size = new Size(150, 35);
            btnTopUp.TabIndex = 5;
            btnTopUp.Text = "Пополнить баланс";
            btnTopUp.Click += btnTopUp_Click;
            // 
            // btnChangePhoto
            // 
            btnChangePhoto.Location = new Point(160, 105);
            btnChangePhoto.Name = "btnChangePhoto";
            btnChangePhoto.Size = new Size(150, 35);
            btnChangePhoto.TabIndex = 6;
            btnChangePhoto.Text = "Сменить фото";
            btnChangePhoto.Click += btnChangePhoto_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(358, 421);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 35);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Выйти";
            btnLogout.Click += btnLogout_Click;
            // 
            // btnEnableService
            // 
            btnEnableService.Location = new Point(20, 420);
            btnEnableService.Name = "btnEnableService";
            btnEnableService.Size = new Size(150, 35);
            btnEnableService.TabIndex = 8;
            btnEnableService.Text = "Включить услугу";
            btnEnableService.Click += btnEnableService_Click;
            // 
            // btnDisableService
            // 
            btnDisableService.Location = new Point(190, 420);
            btnDisableService.Name = "btnDisableService";
            btnDisableService.Size = new Size(150, 35);
            btnDisableService.TabIndex = 9;
            btnDisableService.Text = "Отключить услугу";
            btnDisableService.Click += btnDisableService_Click;
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(358, 380);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(150, 35);
            btnHistory.TabIndex = 10;
            btnHistory.Text = "История";
            btnHistory.Click += btnHistory_Click;
            // 
            // ClientMainForm
            // 
            ClientSize = new Size(600, 500);
            Controls.Add(picProfile);
            Controls.Add(lblName);
            Controls.Add(lblBalance);
            Controls.Add(dgvMyServices);
            Controls.Add(btnCatalog);
            Controls.Add(btnTopUp);
            Controls.Add(btnChangePhoto);
            Controls.Add(btnLogout);
            Controls.Add(btnEnableService);
            Controls.Add(btnDisableService);
            Controls.Add(btnHistory);
            Name = "ClientMainForm";
            Text = "Профиль клиента";
            Load += ClientMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyServices).EndInit();
            ResumeLayout(false);
        }
    }
}
