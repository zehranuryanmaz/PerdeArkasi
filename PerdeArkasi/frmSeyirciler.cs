using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmSeyirciler : Form
    {
        private int _seciliSeyirciID = 0;
        private bool _yukleniyor = false;

        public frmSeyirciler()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Tasarim.Yuvarlat(pnlForm, 10);
            Tasarim.Yuvarlat(pnlGrid, 10);
            Tasarim.Yuvarlat(btnEkle, 8);
            Tasarim.Yuvarlat(btnGuncelle, 8);
            Tasarim.Yuvarlat(btnSil, 8);
            Tasarim.Yuvarlat(btnTemizle, 8);
            Tasarim.Yuvarlat(btnYenile, 8);
            Tasarim.GridBicimle(dgvKayitlar);

            ListeyiYukle();
        }

        private void pnlForm_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlForm, Color.FromArgb(218, 211, 202), 10, 1f);
        }

        private void pnlGrid_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlGrid, Color.FromArgb(218, 211, 202), 10, 1f);
        }

        private void ListeyiYukle()
        {
            try
            {
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_SeyircileriListele");

                _yukleniyor = true;
                dgvKayitlar.DataSource = tablo;

                if (dgvKayitlar.Columns.Contains("SeyirciID"))
                {
                    dgvKayitlar.Columns["SeyirciID"].HeaderText = "Seyirci No";
                    dgvKayitlar.Columns["SeyirciID"].FillWeight = 55;
                }

                if (dgvKayitlar.Columns.Contains("Eposta"))
                {
                    dgvKayitlar.Columns["Eposta"].HeaderText = "E-posta";
                }

                dgvKayitlar.ClearSelection();
                dgvKayitlar.CurrentCell = null;
                _yukleniyor = false;

                _seciliSeyirciID = 0;
                DurumYaz(tablo.Rows.Count + " seyirci listelendi.", false);
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                HataGoster(ex);
            }
        }

        private void dgvKayitlar_CurrentCellChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || dgvKayitlar.CurrentRow == null)
            {
                return;
            }

            DataGridViewRow satir = dgvKayitlar.CurrentRow;

            _seciliSeyirciID = Convert.ToInt32(satir.Cells["SeyirciID"].Value);
            txtAd.Text = Metin(satir.Cells["Ad"].Value);
            txtSoyad.Text = Metin(satir.Cells["Soyad"].Value);
            txtTelefon.Text = Metin(satir.Cells["Telefon"].Value);
            txtEposta.Text = Metin(satir.Cells["Eposta"].Value);

            DurumYaz("Seçilen kayıt: " + txtAd.Text + " " + txtSoyad.Text, false);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_SeyirciEkle",
                    VeriErisim.Parametre("@Ad", SqlDbType.NVarChar, txtAd.Text.Trim()),
                    VeriErisim.Parametre("@Soyad", SqlDbType.NVarChar, txtSoyad.Text.Trim()),
                    VeriErisim.Parametre("@Telefon", SqlDbType.NVarChar, MetinVeyaNull(txtTelefon.Text)),
                    VeriErisim.Parametre("@Eposta", SqlDbType.NVarChar, MetinVeyaNull(txtEposta.Text)));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Yeni seyirci eklendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSeyirciID == 0)
            {
                Uyari("Güncellemek için önce listeden bir seyirci seçin.");
                return;
            }

            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_SeyirciGuncelle",
                    VeriErisim.Parametre("@SeyirciID", SqlDbType.Int, _seciliSeyirciID),
                    VeriErisim.Parametre("@Ad", SqlDbType.NVarChar, txtAd.Text.Trim()),
                    VeriErisim.Parametre("@Soyad", SqlDbType.NVarChar, txtSoyad.Text.Trim()),
                    VeriErisim.Parametre("@Telefon", SqlDbType.NVarChar, MetinVeyaNull(txtTelefon.Text)),
                    VeriErisim.Parametre("@Eposta", SqlDbType.NVarChar, MetinVeyaNull(txtEposta.Text)));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Seyirci güncellendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSeyirciID == 0)
            {
                Uyari("Silmek için önce listeden bir seyirci seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + txtAd.Text + " " + txtSoyad.Text + "\" adlı seyirciyi silmek istiyor musunuz?\n\n" +
                "Seyirciye ait bilet varsa silme işlemi engellenir.",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_SeyirciSil",
                    VeriErisim.Parametre("@SeyirciID", SqlDbType.Int, _seciliSeyirciID));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Seyirci silindi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            DurumYaz("Form temizlendi.", false);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            ListeyiYukle();
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            _seciliSeyirciID = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();

            _yukleniyor = true;
            dgvKayitlar.ClearSelection();
            dgvKayitlar.CurrentCell = null;
            _yukleniyor = false;

            txtAd.Focus();
        }

        private bool Dogrula()
        {
            if (txtAd.Text.Trim().Length == 0)
            {
                Uyari("Seyirci adı boş bırakılamaz.");
                txtAd.Focus();
                return false;
            }

            if (txtSoyad.Text.Trim().Length == 0)
            {
                Uyari("Seyirci soyadı boş bırakılamaz.");
                txtSoyad.Focus();
                return false;
            }

            return true;
        }

        private static string Metin(object deger)
        {
            return (deger == null || deger == DBNull.Value) ? string.Empty : Convert.ToString(deger);
        }

        private static string MetinVeyaNull(string deger)
        {
            deger = (deger ?? string.Empty).Trim();
            return deger.Length == 0 ? null : deger;
        }

        private void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void HataGoster(Exception ex)
        {
            DurumYaz("İşlem başarısız.", false);
            lblDurum.ForeColor = Color.FromArgb(150, 38, 49);

            MessageBox.Show(VeriErisim.HataMesaji(ex), "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void DurumYaz(string mesaj, bool basarili)
        {
            lblDurum.ForeColor = basarili
                ? Color.FromArgb(35, 120, 70)
                : Color.FromArgb(120, 110, 105);

            lblDurum.Text = mesaj;
        }
    }
}
