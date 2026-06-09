using System;
using System.Data;
using Microsoft.Data.SqlClient;

using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class ServiceManagerForm : Form
    {
        public ServiceManagerForm()
        {
            InitializeComponent();
            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnAdd);
            UiStyle.StyleButton(btnEdit);
            UiStyle.StyleButton(btnToggle);
        }

        private void ServiceManagerForm_Load(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void LoadServices()
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT Id, Name, Price, Category, IsActive FROM Services", con);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);

                dgvServices.DataSource = table;
                UiStyle.StyleDataGrid(dgvServices);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var f = new ServiceEditForm(null);
            if (f.ShowDialog() == DialogResult.OK)
                LoadServices();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null) return;

            int id = (int)dgvServices.CurrentRow.Cells["Id"].Value;
            var f = new ServiceEditForm(id);

            if (f.ShowDialog() == DialogResult.OK)
                LoadServices();
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null) return;

            int id = (int)dgvServices.CurrentRow.Cells["Id"].Value;

            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "UPDATE Services SET IsActive = 1 - IsActive WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadServices();
        }
    }
}
