namespace BeltelecomApp
{
    partial class TopUpForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblCurrentBalance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAmount;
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
            this.lblCurrentBalance = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblCurrentBalance
            this.lblCurrentBalance.Location = new System.Drawing.Point(20, 20);
            this.lblCurrentBalance.Size = new System.Drawing.Size(250, 25);

            // label1
            this.label1.Location = new System.Drawing.Point(20, 60);
            this.label1.Text = "Сумма пополнения:";

            // txtAmount
            this.txtAmount.Location = new System.Drawing.Point(160, 60);
            this.txtAmount.Size = new System.Drawing.Size(120, 23);

            // btnOk
            this.btnOk.Location = new System.Drawing.Point(20, 110);
            this.btnOk.Size = new System.Drawing.Size(100, 32);
            this.btnOk.Text = "Пополнить";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(140, 110);
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // TopUpForm
            this.ClientSize = new System.Drawing.Size(300, 170);
            this.Controls.Add(this.lblCurrentBalance);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Text = "Пополнение баланса";
            this.Load += new System.EventHandler(this.TopUpForm_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
