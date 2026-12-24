using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmSalonlar : Form
    {
        private int _seciliSalonID = 0;
        private bool _yukleniyor = false;

        public frmSalonlar()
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
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_SalonlariListele");

                _yukleniyor = true;
                dgvKayitlar.DataSource = tablo;

                if (dgvKayitlar.Columns.Contains("SalonID"))
                {
                    dgvKayitlar.Columns["SalonID"].HeaderText = "Salon No";
                    dgvKayitlar.Columns["SalonID"].FillWeight = 55;
                }

                if (dgvKayitlar.Columns.Contains("SalonAdi"))
                {
                    dgvKayitlar.Columns["SalonAdi"].HeaderText = "Salon Adı";
                }

                dgvKayitlar.ClearSelection();
                dgvKayitlar.CurrentCell = null;
                _yukleniyor = false;

                _seciliSalonID = 0;
                DurumYaz(tablo.Rows.Count + " salon listelendi.", false);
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

            _seciliSalonID = Convert.ToInt32(satir.Cells["SalonID"].Value);
            txtSalonAdi.Text = Metin(satir.Cells["SalonAdi"].Value);

            decimal kapasite = 0;
            decimal.TryParse(Metin(satir.Cells["Kapasite"].Value), out kapasite);
            numKapasite.Value = kapasite;

            DurumYaz("Seçilen kayıt: " + txtSalonAdi.Text, false);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_SalonEkle",
                    VeriErisim.Parametre("@SalonAdi", SqlDbType.NVarChar, txtSalonAdi.Text.Trim()),
                    VeriErisim.Parametre("@Kapasite", SqlDbType.Int, (int)numKapasite.Value));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Yeni salon eklendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSalonID == 0)
            {
                Uyari("Güncellemek için önce listeden bir salon seçin.");
                return;
            }

            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_SalonGuncelle",
                    VeriErisim.Parametre("@SalonID", SqlDbType.Int, _seciliSalonID),
                    VeriErisim.Parametre("@SalonAdi", SqlDbType.NVarChar, txtSalonAdi.Text.Trim()),
                    VeriErisim.Parametre("@Kapasite", SqlDbType.Int, (int)numKapasite.Value));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Salon güncellendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSalonID == 0)
            {
                Uyari("Silmek için önce listeden bir salon seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + txtSalonAdi.Text + "\" salonunu silmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_SalonSil",
                    VeriErisim.Parametre("@SalonID", SqlDbType.Int, _seciliSalonID));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Salon silindi.", true);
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
            _seciliSalonID = 0;
            txtSalonAdi.Clear();
            numKapasite.Value = 0;

            _yukleniyor = true;
            dgvKayitlar.ClearSelection();
            dgvKayitlar.CurrentCell = null;
            _yukleniyor = false;

            txtSalonAdi.Focus();
        }

        private bool Dogrula()
        {
            if (txtSalonAdi.Text.Trim().Length == 0)
            {
                Uyari("Salon adı boş bırakılamaz.");
                txtSalonAdi.Focus();
                return false;
            }

            if (numKapasite.Value <= 0)
            {
                Uyari("Kapasite 1 veya daha büyük olmalıdır.");
                numKapasite.Focus();
                return false;
            }

            return true;
        }

        private static string Metin(object deger)
        {
            return (deger == null || deger == DBNull.Value) ? string.Empty : Convert.ToString(deger);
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
