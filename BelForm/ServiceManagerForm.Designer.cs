namespace BeltelecomApp
{
    partial class ServiceManagerForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvServices;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnToggle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnToggle = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.SuspendLayout();

            // dgvServices
            this.dgvServices.Location = new System.Drawing.Point(20, 20);
            this.dgvServices.Size = new System.Drawing.Size(540, 260);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(20, 300);
            this.btnAdd.Size = new System.Drawing.Size(120, 35);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Location = new System.Drawing.Point(160, 300);
            this.btnEdit.Size = new System.Drawing.Size(120, 35);
            this.btnEdit.Text = "Изменить";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnToggle
            this.btnToggle.Location = new System.Drawing.Point(300, 300);
            this.btnToggle.Size = new System.Drawing.Size(150, 35);
            this.btnToggle.Text = "Вкл / Выкл";
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);

            // ServiceManagerForm
            this.ClientSize = new System.Drawing.Size(600, 360);
            this.Controls.Add(this.dgvServices);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnToggle);

            this.Text = "Управление услугами";
            this.Load += new System.EventHandler(this.ServiceManagerForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
