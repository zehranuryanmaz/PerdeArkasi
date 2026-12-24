using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmOyunlar : Form
    {
        private int _seciliOyunID = 0;
        private bool _yukleniyor = false;

        public frmOyunlar()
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
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_OyunlariListele");

                _yukleniyor = true;
                dgvKayitlar.DataSource = tablo;

                if (dgvKayitlar.Columns.Contains("OyunID"))
                {
                    dgvKayitlar.Columns["OyunID"].HeaderText = "Oyun No";
                    dgvKayitlar.Columns["OyunID"].FillWeight = 55;
                }

                if (dgvKayitlar.Columns.Contains("OyunAdi"))
                {
                    dgvKayitlar.Columns["OyunAdi"].HeaderText = "Oyun Adı";
                }

                if (dgvKayitlar.Columns.Contains("OyunTuru"))
                {
                    dgvKayitlar.Columns["OyunTuru"].HeaderText = "Oyun Türü";
                }

                if (dgvKayitlar.Columns.Contains("Sure"))
                {
                    dgvKayitlar.Columns["Sure"].HeaderText = "Süre (dk)";
                }

                if (dgvKayitlar.Columns.Contains("Aciklama"))
                {
                    dgvKayitlar.Columns["Aciklama"].HeaderText = "Açıklama";
                }

                dgvKayitlar.ClearSelection();
                dgvKayitlar.CurrentCell = null;
                _yukleniyor = false;

                _seciliOyunID = 0;
                DurumYaz(tablo.Rows.Count + " oyun listelendi.", false);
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

            _seciliOyunID = Convert.ToInt32(satir.Cells["OyunID"].Value);
            txtOyunAdi.Text = Metin(satir.Cells["OyunAdi"].Value);
            txtOyunTuru.Text = Metin(satir.Cells["OyunTuru"].Value);
            numSure.Value = Sayi(satir.Cells["Sure"].Value, 0, numSure.Minimum, numSure.Maximum);
            txtAciklama.Text = Metin(satir.Cells["Aciklama"].Value);

            DurumYaz("Seçilen kayıt: " + txtOyunAdi.Text, false);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_OyunEkle",
                    VeriErisim.Parametre("@OyunAdi", SqlDbType.NVarChar, txtOyunAdi.Text.Trim()),
                    VeriErisim.Parametre("@OyunTuru", SqlDbType.NVarChar, MetinVeyaNull(txtOyunTuru.Text)),
                    VeriErisim.Parametre("@Sure", SqlDbType.Int, SureDegeri()),
                    VeriErisim.Parametre("@Aciklama", SqlDbType.NVarChar, MetinVeyaNull(txtAciklama.Text)));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Yeni oyun eklendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOyunID == 0)
            {
                Uyari("Güncellemek için önce listeden bir oyun seçin.");
                return;
            }

            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_OyunGuncelle",
                    VeriErisim.Parametre("@OyunID", SqlDbType.Int, _seciliOyunID),
                    VeriErisim.Parametre("@OyunAdi", SqlDbType.NVarChar, txtOyunAdi.Text.Trim()),
                    VeriErisim.Parametre("@OyunTuru", SqlDbType.NVarChar, MetinVeyaNull(txtOyunTuru.Text)),
                    VeriErisim.Parametre("@Sure", SqlDbType.Int, SureDegeri()),
                    VeriErisim.Parametre("@Aciklama", SqlDbType.NVarChar, MetinVeyaNull(txtAciklama.Text)));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Oyun güncellendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliOyunID == 0)
            {
                Uyari("Silmek için önce listeden bir oyun seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + txtOyunAdi.Text + "\" oyununu silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_OyunSil",
                    VeriErisim.Parametre("@OyunID", SqlDbType.Int, _seciliOyunID));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Oyun silindi.", true);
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
            _seciliOyunID = 0;
            txtOyunAdi.Clear();
            txtOyunTuru.Clear();
            txtAciklama.Clear();
            numSure.Value = 0;

            _yukleniyor = true;
            dgvKayitlar.ClearSelection();
            dgvKayitlar.CurrentCell = null;
            _yukleniyor = false;

            txtOyunAdi.Focus();
        }

        private bool Dogrula()
        {
            if (txtOyunAdi.Text.Trim().Length == 0)
            {
                Uyari("Oyun adı boş bırakılamaz.");
                txtOyunAdi.Focus();
                return false;
            }

            return true;
        }

        private object SureDegeri()
        {
            if (numSure.Value <= 0)
            {
                return null;
            }

            return (int)numSure.Value;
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

        private static decimal Sayi(object deger, decimal varsayilan, decimal alt, decimal ust)
        {
            decimal sonuc;

            if (deger == null || deger == DBNull.Value ||
                !decimal.TryParse(Convert.ToString(deger), out sonuc))
            {
                sonuc = varsayilan;
            }

            if (sonuc < alt) sonuc = alt;
            if (sonuc > ust) sonuc = ust;

            return sonuc;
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
