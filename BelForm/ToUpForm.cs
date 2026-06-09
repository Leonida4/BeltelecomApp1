using System;
using Microsoft.Data.SqlClient;

using System.Globalization;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class TopUpForm : Form
    {
        private readonly Client _client;

        public TopUpForm(Client client)
        {
            InitializeComponent();
            _client = client;

            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnOk);
            UiStyle.StyleButton(btnCancel);
        }

        private void TopUpForm_Load(object sender, EventArgs e)
        {
            lblCurrentBalance.Text = $"Текущий баланс: {_client.Balance:0.00} BYN";
        }

        private void btnOk_Click(object sender, EventArgs e)
        {     
            if (!decimal.TryParse(txtAmount.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount) ||
                amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму");
                return;
            }
            // === ВЫЗОВ ОКНА КАРТЫ ===
            var cardForm = new CardForm(_client);
            if (cardForm.ShowDialog() != DialogResult.OK)
                return; // пользователь отменил

            using (var con = DB.Get())
            {
                con.Open();
                var tran = con.BeginTransaction();

                try
                {    
                    // запись в Payments
                    var cmdPay = new SqlCommand(
                        "INSERT INTO Payments (ClientId, Amount) VALUES (@c,@a)",
                        con, tran);
                    cmdPay.Parameters.AddWithValue("@c", _client.Id);
                    cmdPay.Parameters.AddWithValue("@a", amount);
                    cmdPay.ExecuteNonQuery();

                    // обновление баланса
                    var cmdBal = new SqlCommand(
                        "UPDATE Clients SET Balance = Balance + @a WHERE Id=@id",
                        con, tran);
                    cmdBal.Parameters.AddWithValue("@a", amount);
                    cmdBal.Parameters.AddWithValue("@id", _client.Id);
                    cmdBal.ExecuteNonQuery();

                    tran.Commit();

                    MessageBox.Show("Баланс пополнен");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch
                {
                    tran.Rollback();
                    MessageBox.Show("Ошибка при пополнении");
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
