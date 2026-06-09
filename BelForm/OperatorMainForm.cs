using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class OperatorMainForm : Form
    {
        private readonly User _user;
        private Operator _op;

        public OperatorMainForm(User user)
        {
            InitializeComponent();
            _user = user;

            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnServiceManager);
            UiStyle.StyleButton(btnChangePhoto);
            UiStyle.StyleButton(btnLogout);
            UiStyle.StyleButton(btnAddService);
            UiStyle.StyleButton(btnRemoveService);
        }

        private void OperatorMainForm_Load(object sender, EventArgs e)
        {
            LoadOperator();
            LoadClients();
        }

        private void LoadOperator()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT * FROM Operators WHERE UserId=@u", con);
                cmd.Parameters.AddWithValue("@u", _user.Id);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        MessageBox.Show("Профиль оператора не найден");
                        this.Close();
                        return;
                    }

                    _op = new Operator
                    {
                        Id = (int)r["Id"],
                        UserId = (int)r["UserId"],
                        FullName = r["FullName"].ToString(),
                        Photo = r["Photo"] == DBNull.Value ? null : (byte[])r["Photo"]
                    };
                }
            }

            lblName.Text = _op.FullName;

            if (_op.Photo != null)
            {
                using (var ms = new MemoryStream(_op.Photo))
                    picProfile.Image = Image.FromStream(ms);
            }

            UiStyle.MakeCirclePictureBox(picProfile);
        }

        private void LoadClients()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(@"
SELECT c.Id, c.FullName, c.Email, c.Balance, u.Login
FROM Clients c
JOIN Users u ON c.UserId = u.Id", con);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);

                dgvClients.DataSource = table;
                UiStyle.StyleDataGrid(dgvClients);
            }
        }

        private void LoadClientServices()
        {
            if (dgvClients.CurrentRow == null) return;

            int clientId = (int)dgvClients.CurrentRow.Cells["Id"].Value;

            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(@"
SELECT 
    cs.Id,
    s.Name,
    s.Price,
    cs.ConnectedAt,
    CASE WHEN cs.IsActive = 1 THEN N'Активна' ELSE N'Отключена' END AS Status
FROM ClientServices cs
JOIN Services s ON cs.ServiceId = s.Id
WHERE cs.ClientId = @c", con);

                cmd.Parameters.AddWithValue("@c", clientId);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);

                dgvClientServices.DataSource = table;
                UiStyle.StyleDataGrid(dgvClientServices);
            }
        }

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            LoadClientServices();
        }

        // -----------------------------
        // ПОДКЛЮЧИТЬ / ВКЛЮЧИТЬ УСЛУГУ
        // -----------------------------
        // -----------------------------
        // ПОДКЛЮЧИТЬ / ВКЛЮЧИТЬ УСЛУГУ
        // -----------------------------
        // ПОДКЛЮЧИТЬ / ВКЛЮЧИТЬ УСЛУГУ (оператор)
        private void btnAddService_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null) return;

            int clientId = (int)dgvClients.CurrentRow.Cells["Id"].Value;

            var f = new ServiceSelectForm();
            if (f.ShowDialog() != DialogResult.OK)
                return;

            int serviceId = f.SelectedServiceId;

            using (var con = DB.Get())
            {
                con.Open();

                var check = new SqlCommand(
                    "SELECT Id, IsActive FROM ClientServices WHERE ClientId=@c AND ServiceId=@s",
                    con);
                check.Parameters.AddWithValue("@c", clientId);
                check.Parameters.AddWithValue("@s", serviceId);

                using (var r = check.ExecuteReader())
                {
                    if (r.Read())
                    {
                        int csId = (int)r["Id"];
                        bool active = (bool)r["IsActive"];
                        r.Close();

                        if (!active)
                        {
                            var enable = new SqlCommand(
                                "UPDATE ClientServices SET IsActive = 1, ConnectedAt = GETDATE() WHERE Id=@id",
                                con);
                            enable.Parameters.AddWithValue("@id", csId);
                            enable.ExecuteNonQuery();

                            var hist = new SqlCommand(
                                @"INSERT INTO ClientServiceHistory (ClientId, ServiceId, Action, ActionDate, PerformedBy)
                          SELECT ClientId, ServiceId, N'Включение', GETDATE(), N'Оператор'
                          FROM ClientServices WHERE Id=@id",
                                con);
                            hist.Parameters.AddWithValue("@id", csId);
                            hist.ExecuteNonQuery();

                            LoadClientServices();
                            MessageBox.Show("Услуга успешно включена");
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Эта услуга уже активна");
                            return;
                        }
                    }
                }

                var cmd = new SqlCommand(
                    "INSERT INTO ClientServices (ClientId, ServiceId, IsActive, ConnectedAt) VALUES (@c, @s, 1, GETDATE())",
                    con);

                cmd.Parameters.AddWithValue("@c", clientId);
                cmd.Parameters.AddWithValue("@s", serviceId);
                cmd.ExecuteNonQuery();

                var histNew = new SqlCommand(
                    "INSERT INTO ClientServiceHistory (ClientId, ServiceId, Action, ActionDate, PerformedBy) " +
                    "VALUES (@c, @s, N'Подключение', GETDATE(), N'Оператор')",
                    con);
                histNew.Parameters.AddWithValue("@c", clientId);
                histNew.Parameters.AddWithValue("@s", serviceId);
                histNew.ExecuteNonQuery();
            }

            LoadClientServices();
            MessageBox.Show("Услуга успешно подключена");
        }

        // ОТКЛЮЧИТЬ УСЛУГУ (оператор)
        private void btnRemoveService_Click(object sender, EventArgs e)
        {
            if (dgvClientServices.CurrentRow == null) return;

            int csId = (int)dgvClientServices.CurrentRow.Cells["Id"].Value;

            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "UPDATE ClientServices SET IsActive = 0 WHERE Id=@id", con);

                cmd.Parameters.AddWithValue("@id", csId);
                cmd.ExecuteNonQuery();

                var hist = new SqlCommand(
                    @"INSERT INTO ClientServiceHistory (ClientId, ServiceId, Action, ActionDate, PerformedBy)
              SELECT ClientId, ServiceId, N'Отключение', GETDATE(), N'Оператор'
              FROM ClientServices WHERE Id=@id",
                    con);
                hist.Parameters.AddWithValue("@id", csId);
                hist.ExecuteNonQuery();
            }

            LoadClientServices();
            MessageBox.Show("Услуга отключена");
        }


        private void btnServiceManager_Click(object sender, EventArgs e)
        {
            var f = new ServiceManagerForm();
            f.ShowDialog();
            LoadClients();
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
                            "UPDATE Operators SET Photo=@p WHERE Id=@id", con);
                        cmd.Parameters.AddWithValue("@p", bytes);
                        cmd.Parameters.AddWithValue("@id", _op.Id);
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
    }
}
