namespace BeltelecomApp
{
    partial class CatalogForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvServices;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.ComboBox cbSort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cbSort = new System.Windows.Forms.ComboBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.SuspendLayout();

            // cbSort
            this.cbSort.Location = new System.Drawing.Point(20, 15);
            this.cbSort.Size = new System.Drawing.Size(200, 28);
            this.cbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbSort.Items.AddRange(new object[]
            {
                "По популярности",
                "Цена ↑",
                "Цена ↓"
            });
            this.cbSort.SelectedIndexChanged += new System.EventHandler(this.cbSort_SelectedIndexChanged);

            // dgvServices
            this.dgvServices.Location = new System.Drawing.Point(20, 60);
            this.dgvServices.Size = new System.Drawing.Size(540, 260);
            this.dgvServices.Name = "dgvServices";

            // btnConnect
            this.btnConnect.Location = new System.Drawing.Point(20, 330);
            this.btnConnect.Size = new System.Drawing.Size(150, 35);
            this.btnConnect.Text = "Подключить";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            // CatalogForm
            this.ClientSize = new System.Drawing.Size(600, 390);
            this.Controls.Add(this.cbSort);
            this.Controls.Add(this.dgvServices);
            this.Controls.Add(this.btnConnect);
            this.Text = "Каталог услуг";
            this.Load += new System.EventHandler(this.CatalogForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
