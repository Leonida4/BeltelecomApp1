using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class ClientMainForm : Form
    {
        private readonly User _user;
        private Client _client;

        public ClientMainForm(User user)
        {
            InitializeComponent();
            _user = user;
            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnCatalog);
            UiStyle.StyleButton(btnTopUp);
            UiStyle.StyleButton(btnChangePhoto);
            UiStyle.StyleButton(btnLogout);
            UiStyle.StyleButton(btnEnableService);
            UiStyle.StyleButton(btnDisableService);
            UiStyle.StyleButton(btnHistory);
        }

        private void ClientMainForm_Load(object sender, EventArgs e)
        {
            LoadClient();
            LoadMyServices();
        }

        private void LoadClient()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT * FROM Clients WHERE UserId=@u", con);
                cmd.Parameters.AddWithValue("@u", _user.Id);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        MessageBox.Show("Профиль клиента не найден");
                        this.Close();
                        return;
                    }

                    _client = new Client
                    {
                        Id = (int)r["Id"],
                        UserId = (int)r["UserId"],
                        FullName = r["FullName"].ToString(),
                        Email = r["Email"] as string,
                        Balance = (decimal)r["Balance"],
                        Photo = r["Photo"] == DBNull.Value ? null : (byte[])r["Photo"]
                    };
                }
            }

            lblName.Text = _client.FullName;
            lblBalance.Text = $"Баланс: {_client.Balance:0.00} BYN";

            if (_client.Photo != null)
            {
                using (var ms = new MemoryStream(_client.Photo))
                    picProfile.Image = Image.FromStream(ms);
            }

            UiStyle.MakeCirclePictureBox(picProfile);
        }

        private void LoadMyServices()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(@"
SELECT 
    s.Name AS [Услуга],
    s.Description AS [Описание],
    s.Price AS [Цена],
    cs.ConnectedAt AS [Подключена],
    CASE 
        WHEN cs.IsActive = 1 THEN N'Активна' 
        ELSE N'Отключена' 
    END AS [Статус]
FROM ClientServices cs
JOIN Services s ON cs.ServiceId = s.Id
WHERE cs.ClientId = @c
ORDER BY cs.IsActive DESC, cs.ConnectedAt DESC", con);

                cmd.Parameters.AddWithValue("@c", _client.Id);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);
                dgvMyServices.DataSource = table;

                UiStyle.StyleDataGrid(dgvMyServices);
            }
        }

        private void btnCatalog_Click(object sender, EventArgs e)
        {
            var f = new CatalogForm(_client);
            f.ShowDialog();
            ReloadBalance();
            LoadMyServices();
        }

        private void ReloadBalance()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand("SELECT Balance FROM Clients WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", _client.Id);
                _client.Balance = (decimal)cmd.ExecuteScalar();
            }
            lblBalance.Text = $"Баланс: {_client.Balance:0.00} BYN";
        }

        private void btnTopUp_Click(object sender, EventArgs e)
        {
            var f = new TopUpForm(_client);
            if (f.ShowDialog() == DialogResult.OK)
                ReloadBalance();
        }

        private void btnChangePhoto_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var bytes = File.ReadAllBytes(ofd.FileName);

                    using (var con = DB.Get())
                    {
                        con.Open();
                        var cmd = new SqlCommand(
                            "UPDATE Clients SET Photo=@p WHERE Id=@id", con);
                        cmd.Parameters.AddWithValue("@p", bytes);
                        cmd.Parameters.AddWithValue("@id", _client.Id);
                        cmd.ExecuteNonQuery();
                    }

                    using (var ms = new MemoryStream(bytes))
                        picProfile.Image = Image.FromStream(ms);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }

        // Включить услугу (клиент)
        private void btnEnableService_Click(object sender, EventArgs e)
        {
            if (dgvMyServices.CurrentRow == null)
            {
                MessageBox.Show("Выберите услугу");
                return;
            }

            string serviceName = dgvMyServices.CurrentRow.Cells["Услуга"].Value.ToString();

            using (var con = DB.Get())
            {
                con.Open();

                var getId = new SqlCommand("SELECT Id FROM Services WHERE Name=@n", con);
                getId.Parameters.AddWithValue("@n", serviceName);
                int serviceId = (int)getId.ExecuteScalar();

                var cmd = new SqlCommand(
                    "UPDATE ClientServices SET IsActive = 1 WHERE ClientId=@c AND ServiceId=@s",
                    con);
                cmd.Parameters.AddWithValue("@c", _client.Id);
                cmd.Parameters.AddWithValue("@s", serviceId);
                cmd.ExecuteNonQuery();

                var log = new SqlCommand(
                    "INSERT INTO ClientServiceHistory (ClientId, ServiceId, Action, ActionDate, PerformedBy) " +
                    "VALUES (@c, @s, N'Включение', GETDATE(), N'Клиент')",
                    con);
                log.Parameters.AddWithValue("@c", _client.Id);
                log.Parameters.AddWithValue("@s", serviceId);
                log.ExecuteNonQuery();
            }

            LoadMyServices();
            MessageBox.Show("Услуга включена");
        }

        // Отключить услугу (клиент)
        private void btnDisableService_Click(object sender, EventArgs e)
        {
            if (dgvMyServices.CurrentRow == null)
            {
                MessageBox.Show("Выберите услугу");
                return;
            }

            string serviceName = dgvMyServices.CurrentRow.Cells["Услуга"].Value.ToString();

            using (var con = DB.Get())
            {
                con.Open();

                var getId = new SqlCommand("SELECT Id FROM Services WHERE Name=@n", con);
                getId.Parameters.AddWithValue("@n", serviceName);
                int serviceId = (int)getId.ExecuteScalar();

                var cmd = new SqlCommand(
                    "UPDATE ClientServices SET IsActive = 0 WHERE ClientId=@c AND ServiceId=@s",
                    con);
                cmd.Parameters.AddWithValue("@c", _client.Id);
                cmd.Parameters.AddWithValue("@s", serviceId);
                cmd.ExecuteNonQuery();

                var log = new SqlCommand(
                    "INSERT INTO ClientServiceHistory (ClientId, ServiceId, Action, ActionDate, PerformedBy) " +
                    "VALUES (@c, @s, N'Отключение', GETDATE(), N'Клиент')",
                    con);
                log.Parameters.AddWithValue("@c", _client.Id);
                log.Parameters.AddWithValue("@s", serviceId);
                log.ExecuteNonQuery();
            }

            LoadMyServices();
            MessageBox.Show("Услуга отключена");
        }

        // История
        private void btnHistory_Click(object sender, EventArgs e)
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(@"
SELECT 
    s.Name AS [Услуга],
    h.Action AS [Действие],
    h.ActionDate AS [Дата],
    h.PerformedBy AS [Кто]
FROM ClientServiceHistory h
JOIN Services s ON h.ServiceId = s.Id
WHERE h.ClientId = @c
ORDER BY h.ActionDate DESC", con);

                cmd.Parameters.AddWithValue("@c", _client.Id);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);

                var f = new HistoryForm(table);
                f.ShowDialog();
            }
        }
    }
}
