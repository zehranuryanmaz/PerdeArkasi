using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmOyuncular : Form
    {
        private int _seciliOyuncuID = 0;
        private bool _yukleniyor = false;

        public frmOyuncular()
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

            OyunlariYukle();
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

        /// <summary>
        /// Oyun listesini combo kutusuna doldurur (sp_OyunlariListele).
        /// </summary>
        private void OyunlariYukle()
        {
            try
            {
                DataTable oyunlar = VeriErisim.TabloGetir("dbo.sp_OyunlariListele");
                DataTable secenekler = Secenekler.YeniTablo();

                foreach (DataRow satir in oyunlar.Rows)
                {
                    Secenekler.Ekle(secenekler,
                        Convert.ToInt32(satir["OyunID"]),
                        Metin(satir["OyunAdi"]));
                }

                Secenekler.Bagla(cmbOyun, secenekler);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void ListeyiYukle()
        {
            try
            {
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_OyunculariListele");

                _yukleniyor = true;
                dgvKayitlar.DataSource = tablo;

                if (dgvKayitlar.Columns.Contains("OyuncuID"))
                {
                    dgvKayitlar.Columns["OyuncuID"].HeaderText = "Oyuncu No";
                    dgvKayitlar.Columns["OyuncuID"].FillWeight = 55;
                }

                if (dgvKayitlar.Columns.Contains("OyunID"))
                {
                    dgvKayitlar.Columns["OyunID"].HeaderText = "Oyun No";
                }

                dgvKayitlar.ClearSelection();
                dgvKayitlar.CurrentCell = null;
                _yukleniyor = false;

                _seciliOyuncuID = 0;
                DurumYaz(tablo.Rows.Count + " oyuncu listelendi.", false);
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

            _seciliOyuncuID = Convert.ToInt32(satir.Cells["OyuncuID"].Value);
            cmbOyun.SelectedValue = Convert.ToInt32(satir.Cells["OyunID"].Value);
            txtAd.Text = Metin(satir.Cells["Ad"].Value);
            txtSoyad.Text = Metin(satir.Cells["Soyad"].Value);
            txtTelefon.Text = Metin(satir.Cells["Telefon"].Value);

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
                VeriErisim.Calistir("dbo.sp_OyuncuEkle",
                    VeriErisim.Parametre("@OyunID", SqlDbType.Int, Secenekler.SeciliID(cmbOyun)),
                    VeriErisim.Parametre("@Ad", SqlDbType.NVarChar, txtAd.Text.Trim()),
                    VeriErisim.Parametre("@Soyad", SqlDbType.NVarChar, txtSoyad.Text.Trim()),
                    VeriErisim.Parametre("@Telefon", SqlDbType.NVarChar, MetinVeyaNull(txtTelefon.Text)));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Yeni oyuncu eklendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOyuncuID == 0)
            {
                Uyari("Güncellemek için önce listeden bir oyuncu seçin.");
                return;
            }

            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_OyuncuGuncelle",
                    VeriErisim.Parametre("@OyuncuID", SqlDbType.Int, _seciliOyuncuID),
                    VeriErisim.Parametre("@OyunID", SqlDbType.Int, Secenekler.SeciliID(cmbOyun)),
                    VeriErisim.Parametre("@Ad", SqlDbType.NVarChar, txtAd.Text.Trim()),
                    VeriErisim.Parametre("@Soyad", SqlDbType.NVarChar, txtSoyad.Text.Trim()),
                    VeriErisim.Parametre("@Telefon", SqlDbType.NVarChar, MetinVeyaNull(txtTelefon.Text)));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Oyuncu güncellendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliOyuncuID == 0)
            {
                Uyari("Silmek için önce listeden bir oyuncu seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + txtAd.Text + " " + txtSoyad.Text + "\" adlı oyuncuyu silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_OyuncuSil",
                    VeriErisim.Parametre("@OyuncuID", SqlDbType.Int, _seciliOyuncuID));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Oyuncu silindi.", true);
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
            _seciliOyuncuID = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();

            if (cmbOyun.Items.Count > 0)
            {
                cmbOyun.SelectedIndex = 0;
            }

            _yukleniyor = true;
            dgvKayitlar.ClearSelection();
            dgvKayitlar.CurrentCell = null;
            _yukleniyor = false;

            txtAd.Focus();
        }

        private bool Dogrula()
        {
            if (Secenekler.SeciliID(cmbOyun) == 0)
            {
                Uyari("Lütfen bir oyun seçin.");
                cmbOyun.Focus();
                return false;
            }

            if (txtAd.Text.Trim().Length == 0)
            {
                Uyari("Oyuncu adı boş bırakılamaz.");
                txtAd.Focus();
                return false;
            }

            if (txtSoyad.Text.Trim().Length == 0)
            {
                Uyari("Oyuncu soyadı boş bırakılamaz.");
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
