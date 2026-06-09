using System;
using System.Drawing;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public static class UiStyle
    {
        public static Color Primary = Color.FromArgb(120, 81, 169);   // фиолетовый
        public static Color PrimaryDark = Color.FromArgb(90, 60, 130);
        public static Color Accent = Color.FromArgb(186, 104, 200);
        public static Color Background = Color.White;
        public static Color TextMain = Color.FromArgb(33, 33, 33);

        public static void StyleForm(Form f)
        {
            f.BackColor = Background;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        }

        public static void StyleButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Primary;
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;

            b.MouseEnter += (s, e) =>
            {
                b.BackColor = PrimaryDark;
            };
            b.MouseLeave += (s, e) =>
            {
                b.BackColor = Primary;
            };
        }

        public static void StyleHeaderLabel(Label l)
        {
            l.ForeColor = PrimaryDark;
            l.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        }

        public static void StyleDataGrid(DataGridView g)
        {
            g.BackgroundColor = Background;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
        }

        public static void MakeCirclePictureBox(PictureBox pic)
        {
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.Transparent;
            pic.Paint += (s, e) =>
            {
                var gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, pic.Width - 1, pic.Height - 1);
                pic.Region = new Region(gp);
            };
        }
    }
}
