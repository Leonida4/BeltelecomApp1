namespace BeltelecomApp
{
    partial class ServiceSelectForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvServices;
        private Button btnSelect;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvServices = new DataGridView();
            this.btnSelect = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.SuspendLayout();

            // dgvServices
            this.dgvServices.Location = new System.Drawing.Point(20, 20);
            this.dgvServices.Size = new System.Drawing.Size(500, 250);

            // btnSelect
            this.btnSelect.Location = new System.Drawing.Point(20, 290);
            this.btnSelect.Size = new System.Drawing.Size(150, 35);
            this.btnSelect.Text = "Выбрать";
            this.btnSelect.Click += new EventHandler(this.btnSelect_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(550, 350);
            this.Controls.Add(this.dgvServices);
            this.Controls.Add(this.btnSelect);
            this.Text = "Выбор услуги";
            this.Load += new EventHandler(this.ServiceSelectForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
