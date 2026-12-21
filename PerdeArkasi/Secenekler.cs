using System;
using System.Data;
using System.Windows.Forms;

namespace PerdeArkasi
{
    /// <summary>
    /// ComboBox kutularini ID / Metin ikilisiyle doldurmak icin kullanilan kucuk yardimci.
    /// </summary>
    internal static class Secenekler
    {
        public static DataTable YeniTablo()
        {
            DataTable tablo = new DataTable();
            tablo.Columns.Add("ID", typeof(int));
            tablo.Columns.Add("Metin", typeof(string));
            return tablo;
        }

        public static void Ekle(DataTable tablo, int id, string metin)
        {
            tablo.Rows.Add(id, metin);
        }

        public static void Bagla(ComboBox combo, DataTable tablo)
        {
            combo.DataSource = tablo;
            combo.DisplayMember = "Metin";
            combo.ValueMember = "ID";
        }

        public static int SeciliID(ComboBox combo)
        {
            if (combo == null || combo.SelectedValue == null)
            {
                return 0;
            }

            int id;
            return int.TryParse(combo.SelectedValue.ToString(), out id) ? id : 0;
        }
    }
}
