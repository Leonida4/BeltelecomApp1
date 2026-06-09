namespace BeltelecomApp
{
    partial class CardForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtCardNumber;
        private TextBox txtMonth;
        private TextBox txtYear;
        private TextBox txtCvv;
        private CheckBox chkSave;
        private Button btnPay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtCardNumber = new TextBox();
            txtMonth = new TextBox();
            txtYear = new TextBox();
            txtCvv = new TextBox();
            chkSave = new CheckBox();
            btnPay = new Button();
            SuspendLayout();
            // 
            // txtCardNumber
            // 
            txtCardNumber.Location = new Point(30, 30);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.PlaceholderText = "Номер карты";
            txtCardNumber.Size = new Size(250, 27);
            txtCardNumber.TabIndex = 0;
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(30, 80);
            txtMonth.Name = "txtMonth";
            txtMonth.PlaceholderText = "MM";
            txtMonth.Size = new Size(50, 27);
            txtMonth.TabIndex = 1;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(100, 80);
            txtYear.Name = "txtYear";
            txtYear.PlaceholderText = "YY";
            txtYear.Size = new Size(60, 27);
            txtYear.TabIndex = 2;
            // 
            // txtCvv
            // 
            txtCvv.Location = new Point(180, 80);
            txtCvv.Name = "txtCvv";
            txtCvv.PlaceholderText = "CVV";
            txtCvv.Size = new Size(60, 27);
            txtCvv.TabIndex = 3;
            // 
            // chkSave
            // 
            chkSave.Location = new Point(30, 130);
            chkSave.Name = "chkSave";
            chkSave.Size = new Size(178, 24);
            chkSave.TabIndex = 4;
            chkSave.Text = "Сохранить карту";
            // 
            // btnPay
            // 
            btnPay.Location = new Point(30, 180);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(210, 40);
            btnPay.TabIndex = 5;
            btnPay.Text = "Оплатить";
            btnPay.Click += btnPay_Click;
            // 
            // CardForm
            // 
            ClientSize = new Size(300, 260);
            Controls.Add(txtCardNumber);
            Controls.Add(txtMonth);
            Controls.Add(txtYear);
            Controls.Add(txtCvv);
            Controls.Add(chkSave);
            Controls.Add(btnPay);
            Name = "CardForm";
            Text = "Оплата";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
