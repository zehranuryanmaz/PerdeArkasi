using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PerdeArkasi
{
    /// <summary>
    /// Formlarda yuvarlatilmis kose ve kenarlik cizmek icin kullanilan kucuk yardimci sinif.
    /// </summary>
    internal static class Tasarim
    {
        public static GraphicsPath YuvarlakYol(RectangleF alan, float yaricap)
        {
            GraphicsPath yol = new GraphicsPath();

            if (yaricap <= 0f)
            {
                yol.AddRectangle(alan);
                return yol;
            }

            float cap = yaricap * 2f;
            if (cap > alan.Width) cap = alan.Width;
            if (cap > alan.Height) cap = alan.Height;

            yol.AddArc(alan.X, alan.Y, cap, cap, 180f, 90f);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270f, 90f);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0f, 90f);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90f, 90f);
            yol.CloseFigure();

            return yol;
        }

        /// <summary>
        /// Kontrolun koselerini yuvarlatir (arka plan rengi boylece kose disina tasmaz).
        /// </summary>
        public static void Yuvarlat(Control kontrol, int yaricap)
        {
            if (kontrol == null || kontrol.Width <= 0 || kontrol.Height <= 0)
            {
                return;
            }

            using (GraphicsPath yol = YuvarlakYol(
                new RectangleF(0f, 0f, kontrol.Width, kontrol.Height), yaricap))
            {
                Region eskiBolge = kontrol.Region;
                kontrol.Region = new Region(yol);

                if (eskiBolge != null)
                {
                    eskiBolge.Dispose();
                }
            }
        }

        /// <summary>
        /// Yuvarlatilmis kenarlik cizer. Kontrolun Paint olayinda cagrilmalidir.
        /// </summary>
        public static void KenarlikCiz(Graphics grafik, Control kontrol, Color renk, int yaricap, float kalinlik)
        {
            if (kontrol == null || kontrol.Width <= 1 || kontrol.Height <= 1)
            {
                return;
            }

            grafik.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF alan = new RectangleF(
                kalinlik / 2f,
                kalinlik / 2f,
                kontrol.Width - kalinlik,
                kontrol.Height - kalinlik);

            using (GraphicsPath yol = YuvarlakYol(alan, yaricap))
            using (Pen kalem = new Pen(renk, kalinlik))
            {
                grafik.DrawPath(kalem, yol);
            }
        }

        /// <summary>
        /// Tum formlarda ayni gorunumde olmasi icin DataGridView'i bicimlendirir.
        /// </summary>
        public static void GridBicimle(DataGridView grid)
        {
            if (grid == null)
            {
                return;
            }

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(232, 226, 216);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(84, 21, 47);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(84, 21, 47);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(51, 51, 51);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 199, 211);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 51, 51);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(251, 246, 238);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 32;
        }
    }
}
