namespace BeltelecomApp
{
    partial class ServiceEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.CheckBox chkIsActive;

        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtDescription = new TextBox();
            txtPrice = new TextBox();
            txtCategory = new TextBox();
            chkIsActive = new CheckBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            label1.Text = "Название:";
            // 
            // label2
            // 
            label2.Location = new Point(20, 60);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 2;
            label2.Text = "Описание:";
            // 
            // label3
            // 
            label3.Location = new Point(20, 140);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 4;
            label3.Text = "Цена:";
            // 
            // label4
            // 
            label4.Location = new Point(20, 180);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 6;
            label4.Text = "Категория:";
            // 
            // label5
            // 
            label5.Location = new Point(20, 220);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 8;
            label5.Text = "Активна:";
            // 
            // txtName
            // 
            txtName.Location = new Point(140, 20);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 27);
            txtName.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(140, 60);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(220, 60);
            txtDescription.TabIndex = 3;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(140, 140);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(120, 27);
            txtPrice.TabIndex = 5;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(140, 180);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(220, 27);
            txtCategory.TabIndex = 7;
            // 
            // chkIsActive
            // 
            chkIsActive.Location = new Point(140, 220);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(20, 20);
            chkIsActive.TabIndex = 9;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(40, 270);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(120, 35);
            btnOk.TabIndex = 10;
            btnOk.Text = "Сохранить";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(200, 270);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;
            // 
            // ServiceEditForm
            // 
            ClientSize = new Size(417, 330);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(txtDescription);
            Controls.Add(label3);
            Controls.Add(txtPrice);
            Controls.Add(label4);
            Controls.Add(txtCategory);
            Controls.Add(label5);
            Controls.Add(chkIsActive);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Name = "ServiceEditForm";
            Text = "Редактирование услуги";
            Load += ServiceEditForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
