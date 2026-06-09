using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class ServiceSelectForm : Form
    {
        public int SelectedServiceId { get; private set; }

        public ServiceSelectForm()
        {
            InitializeComponent();
            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnSelect);
        }

        private void ServiceSelectForm_Load(object sender, EventArgs e)
        {
            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT Id, Name, Price, Category FROM Services WHERE IsActive = 1", con);

                var da = new SqlDataAdapter(cmd);
                var table = new DataTable();
                da.Fill(table);

                dgvServices.DataSource = table;
                UiStyle.StyleDataGrid(dgvServices);
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null) return;

            SelectedServiceId = (int)dgvServices.CurrentRow.Cells["Id"].Value;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
