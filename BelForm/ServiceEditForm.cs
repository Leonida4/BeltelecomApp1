using System;
using Microsoft.Data.SqlClient;

using System.Globalization;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class ServiceEditForm : Form
    {
        private readonly int? _serviceId;

        public ServiceEditForm(int? serviceId)
        {
            InitializeComponent();
            _serviceId = serviceId;

            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnOk);
            UiStyle.StyleButton(btnCancel);
        }

        private void ServiceEditForm_Load(object sender, EventArgs e)
        {
            if (_serviceId.HasValue)
            {
                using (var con = DB.Get())
                {
                    con.Open();
                    var cmd = new SqlCommand(
                        "SELECT * FROM Services WHERE Id=@id", con);
                    cmd.Parameters.AddWithValue("@id", _serviceId.Value);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtName.Text = r["Name"].ToString();
                            txtDescription.Text = r["Description"].ToString();
                            txtPrice.Text = ((decimal)r["Price"]).ToString("0.00");
                            txtCategory.Text = r["Category"].ToString();
                            chkIsActive.Checked = (bool)r["IsActive"];
                        }
                    }
                }
            }
            else
            {
                chkIsActive.Checked = true;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'),
                NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
            {
                MessageBox.Show("Некорректная цена");
                return;
            }

            using (var con = DB.Get())
            {
                con.Open();

                SqlCommand cmd;

                if (_serviceId.HasValue)
                {
                    cmd = new SqlCommand(@"
UPDATE Services
SET Name=@n, Description=@d, Price=@p, Category=@c, IsActive=@a
WHERE Id=@id", con);

                    cmd.Parameters.AddWithValue("@id", _serviceId.Value);
                }
                else
                {
                    cmd = new SqlCommand(@"
INSERT INTO Services (Name, Description, Price, Category, IsActive)
VALUES (@n,@d,@p,@c,@a)", con);
                }

                cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@d", (object)txtDescription.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@c", (object)txtCategory.Text.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@a", chkIsActive.Checked);

                cmd.ExecuteNonQuery();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
