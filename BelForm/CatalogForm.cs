using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class CatalogForm : Form
    {
        private readonly Client _client;

        public CatalogForm(Client client)
        {
            InitializeComponent();
            _client = client;

            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnConnect);
        }

        private void CatalogForm_Load(object sender, EventArgs e)
        {
            cbSort.SelectedIndex = 0;
            LoadServices();
        }

        private void LoadServices()
        {
            string orderBy = "";

            switch (cbSort.SelectedItem.ToString())
            {
                case "По популярности":
                    orderBy = "ORDER BY 6 DESC"; // сортировка по колонке Популярность
                    break;

                case "Цена ↑":
                    orderBy = "ORDER BY s.Price ASC";
                    break;

                case "Цена ↓":
                    orderBy = "ORDER BY s.Price DESC";
                    break;
            }

            using (var con = DB.Get())
            {
                con.Open();

                var cmd = new SqlCommand($@"
SELECT 
    s.Id,
    s.Name AS [Название],
    s.Description AS [Описание],
    s.Price AS [Цена],
    s.Category AS [Категория],
    ISNULL(pop.CountUsed, 0) AS [Популярность]
FROM Services s
LEFT JOIN (
    SELECT ServiceId, COUNT(*) AS CountUsed
    FROM ClientServices
    GROUP BY ServiceId
) pop ON pop.ServiceId = s.Id
WHERE s.IsActive = 1
{orderBy}", con);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);

                dgvServices.DataSource = table;
                UiStyle.StyleDataGrid(dgvServices);
            }
        }


        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null)
            {
                MessageBox.Show("Выберите услугу");
                return;
            }

            int serviceId = (int)dgvServices.CurrentRow.Cells["Id"].Value;

            using (var con = DB.Get())
            {
                con.Open();

                var checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM ClientServices WHERE ClientId=@c AND ServiceId=@s",
                    con);
                checkCmd.Parameters.AddWithValue("@c", _client.Id);
                checkCmd.Parameters.AddWithValue("@s", serviceId);

                if ((int)checkCmd.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Услуга уже подключена");
                    return;
                }

                var priceCmd = new SqlCommand(
                    "SELECT Price FROM Services WHERE Id=@id", con);
                priceCmd.Parameters.AddWithValue("@id", serviceId);
                decimal price = (decimal)priceCmd.ExecuteScalar();

                var balCmd = new SqlCommand(
                    "SELECT Balance FROM Clients WHERE Id=@id", con);
                balCmd.Parameters.AddWithValue("@id", _client.Id);
                decimal balance = (decimal)balCmd.ExecuteScalar();

                if (balance < price)
                {
                    MessageBox.Show("Недостаточно средств");
                    return;
                }

                var tran = con.BeginTransaction();
                try
                {
                    var updBal = new SqlCommand(
                        "UPDATE Clients SET Balance = Balance - @p WHERE Id=@id",
                        con, tran);
                    updBal.Parameters.AddWithValue("@p", price);
                    updBal.Parameters.AddWithValue("@id", _client.Id);
                    updBal.ExecuteNonQuery();

                    var ins = new SqlCommand(
                        "INSERT INTO ClientServices (ClientId, ServiceId, IsActive, ConnectedAt) VALUES (@c,@s,1,GETDATE())",
                        con, tran);
                    ins.Parameters.AddWithValue("@c", _client.Id);
                    ins.Parameters.AddWithValue("@s", serviceId);
                    ins.ExecuteNonQuery();

                    var hist = new SqlCommand(
                        "INSERT INTO ClientServiceHistory (ClientId, ServiceId, Action, ActionDate, PerformedBy) " +
                        "VALUES (@c, @s, N'Подключение', GETDATE(), N'Клиент')",
                        con, tran);
                    hist.Parameters.AddWithValue("@c", _client.Id);
                    hist.Parameters.AddWithValue("@s", serviceId);
                    hist.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Услуга успешно подключена");

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch
                {
                    tran.Rollback();
                    MessageBox.Show("Ошибка при подключении услуги");
                }
            }
        }
    }
}
