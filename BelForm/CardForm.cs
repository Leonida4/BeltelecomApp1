using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BeltelecomApp
{
    public partial class CardForm : Form
    {
        private Client _client;

        public CardForm(Client client)
        {
            InitializeComponent();
            _client = client;
            LoadSavedCard();
        }

        private void LoadSavedCard()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT TOP 1 * FROM SavedCards WHERE ClientId=@c",
                    con);
                cmd.Parameters.AddWithValue("@c", _client.Id);

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        txtCardNumber.Text = r["CardNumber"].ToString();
                        txtMonth.Text = r["ExpMonth"].ToString();
                        txtYear.Text = r["ExpYear"].ToString();
                        txtCvv.Text = r["Cvv"].ToString();
                        chkSave.Checked = true;
                    }
                }
            }
        }

        private void SaveCard()
        {
            using (var con = DB.Get())
            {
                con.Open();

                // удаляем старую карту
                var del = new SqlCommand(
                    "DELETE FROM SavedCards WHERE ClientId=@c", con);
                del.Parameters.AddWithValue("@c", _client.Id);
                del.ExecuteNonQuery();

                // добавляем новую
                var cmd = new SqlCommand(
                    "INSERT INTO SavedCards (ClientId, CardNumber, ExpMonth, ExpYear, Cvv) " +
                    "VALUES (@c, @n, @m, @y, @v)", con);

                cmd.Parameters.AddWithValue("@c", _client.Id);
                cmd.Parameters.AddWithValue("@n", txtCardNumber.Text);
                cmd.Parameters.AddWithValue("@m", int.Parse(txtMonth.Text));
                cmd.Parameters.AddWithValue("@y", int.Parse(txtYear.Text));
                cmd.Parameters.AddWithValue("@v", txtCvv.Text);

                cmd.ExecuteNonQuery();
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text) ||
                string.IsNullOrWhiteSpace(txtMonth.Text) ||
                string.IsNullOrWhiteSpace(txtYear.Text) ||
                string.IsNullOrWhiteSpace(txtCvv.Text))
            {
                MessageBox.Show("Заполните все поля карты");
                return;
            }

            if (chkSave.Checked)
                SaveCard();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
