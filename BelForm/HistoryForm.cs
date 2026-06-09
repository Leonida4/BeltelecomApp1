using System.Data;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class HistoryForm : Form
    {
        private readonly DataTable _table;

        public HistoryForm(DataTable table)
        {
            InitializeComponent();
            _table = table;
        }

        private void HistoryForm_Load(object sender, System.EventArgs e)
        {
            dgvHistory.DataSource = _table;
            UiStyle.StyleForm(this);
            UiStyle.StyleDataGrid(dgvHistory);

            if (dgvHistory.Columns.Contains("Услуга"))
                dgvHistory.Columns["Услуга"].Width = 150;
            if (dgvHistory.Columns.Contains("Действие"))
                dgvHistory.Columns["Действие"].Width = 120;
            if (dgvHistory.Columns.Contains("Дата"))
                dgvHistory.Columns["Дата"].Width = 150;
            if (dgvHistory.Columns.Contains("Кто"))
                dgvHistory.Columns["Кто"].Width = 100;
        }
    }
}
