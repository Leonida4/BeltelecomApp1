namespace BeltelecomApp
{
    partial class OperatorMainForm
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox picProfile;
        private Label lblName;
        private DataGridView dgvClients;
        private DataGridView dgvClientServices;

        private Button btnServiceManager;
        private Button btnChangePhoto;
        private Button btnLogout;

        private Button btnAddService;
        private Button btnRemoveService;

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
            dgvClients = new DataGridView();
            dgvClientServices = new DataGridView();
            btnServiceManager = new Button();
            btnChangePhoto = new Button();
            btnLogout = new Button();
            btnAddService = new Button();
            btnRemoveService = new Button();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvClientServices).BeginInit();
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
            lblName.Location = new Point(160, 40);
            lblName.Name = "lblName";
            lblName.Size = new Size(300, 25);
            lblName.TabIndex = 1;
            // 
            // dgvClients
            // 
            dgvClients.ColumnHeadersHeight = 29;
            dgvClients.Location = new Point(20, 160);
            dgvClients.Name = "dgvClients";
            dgvClients.RowHeadersWidth = 51;
            dgvClients.Size = new Size(350, 250);
            dgvClients.TabIndex = 2;
            dgvClients.SelectionChanged += dgvClients_SelectionChanged;
            // 
            // dgvClientServices
            // 
            dgvClientServices.ColumnHeadersHeight = 29;
            dgvClientServices.Location = new Point(390, 160);
            dgvClientServices.Name = "dgvClientServices";
            dgvClientServices.RowHeadersWidth = 51;
            dgvClientServices.Size = new Size(350, 250);
            dgvClientServices.TabIndex = 3;
            // 
            // btnServiceManager
            // 
            btnServiceManager.Location = new Point(20, 430);
            btnServiceManager.Name = "btnServiceManager";
            btnServiceManager.Size = new Size(150, 35);
            btnServiceManager.TabIndex = 4;
            btnServiceManager.Text = "Управление услугами";
            btnServiceManager.Click += btnServiceManager_Click;
            // 
            // btnChangePhoto
            // 
            btnChangePhoto.Location = new Point(160, 105);
            btnChangePhoto.Name = "btnChangePhoto";
            btnChangePhoto.Size = new Size(150, 35);
            btnChangePhoto.TabIndex = 5;
            btnChangePhoto.Text = "Сменить фото";
            btnChangePhoto.Click += btnChangePhoto_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(580, 481);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 35);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Выйти";
            btnLogout.Click += btnLogout_Click;
            // 
            // btnAddService
            // 
            btnAddService.Location = new Point(390, 430);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(160, 35);
            btnAddService.TabIndex = 7;
            btnAddService.Text = "Подключить услугу";
            btnAddService.Click += btnAddService_Click;
            // 
            // btnRemoveService
            // 
            btnRemoveService.Location = new Point(580, 430);
            btnRemoveService.Name = "btnRemoveService";
            btnRemoveService.Size = new Size(160, 35);
            btnRemoveService.TabIndex = 8;
            btnRemoveService.Text = "Отключить услугу";
            btnRemoveService.Click += btnRemoveService_Click;
            // 
            // OperatorMainForm
            // 
            ClientSize = new Size(770, 540);
            Controls.Add(picProfile);
            Controls.Add(lblName);
            Controls.Add(dgvClients);
            Controls.Add(dgvClientServices);
            Controls.Add(btnServiceManager);
            Controls.Add(btnChangePhoto);
            Controls.Add(btnLogout);
            Controls.Add(btnAddService);
            Controls.Add(btnRemoveService);
            Name = "OperatorMainForm";
            Text = "Панель оператора";
            Load += OperatorMainForm_Load;
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvClientServices).EndInit();
            ResumeLayout(false);
        }
    }
}
