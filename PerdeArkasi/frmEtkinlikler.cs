using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmEtkinlikler : Form
    {
        private int _seciliEtkinlikID = 0;
        private bool _yukleniyor = false;

        public frmEtkinlikler()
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

            SecenekleriYukle();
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
        /// Oyun ve salon combo kutularini sp_OyunlariListele / sp_SalonlariListele ile doldurur.
        /// </summary>
        private void SecenekleriYukle()
        {
            try
            {
                DataTable oyunlar = VeriErisim.TabloGetir("dbo.sp_OyunlariListele");
                DataTable oyunSecenekleri = Secenekler.YeniTablo();

                foreach (DataRow satir in oyunlar.Rows)
                {
                    Secenekler.Ekle(oyunSecenekleri,
                        Convert.ToInt32(satir["OyunID"]),
                        Metin(satir["OyunAdi"]));
                }

                Secenekler.Bagla(cmbOyun, oyunSecenekleri);

                DataTable salonlar = VeriErisim.TabloGetir("dbo.sp_SalonlariListele");
                DataTable salonSecenekleri = Secenekler.YeniTablo();

                foreach (DataRow satir in salonlar.Rows)
                {
                    Secenekler.Ekle(salonSecenekleri,
                        Convert.ToInt32(satir["SalonID"]),
                        Metin(satir["SalonAdi"]) + " (" + Metin(satir["Kapasite"]) + " kişi)");
                }

                Secenekler.Bagla(cmbSalon, salonSecenekleri);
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
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_EtkinlikleriListele");

                _yukleniyor = true;
                dgvKayitlar.DataSource = tablo;

                if (dgvKayitlar.Columns.Contains("EtkinlikID"))
                {
                    dgvKayitlar.Columns["EtkinlikID"].HeaderText = "Etkinlik No";
                    dgvKayitlar.Columns["EtkinlikID"].FillWeight = 55;
                }

                if (dgvKayitlar.Columns.Contains("OyunID"))
                {
                    dgvKayitlar.Columns["OyunID"].HeaderText = "Oyun No";
                }

                if (dgvKayitlar.Columns.Contains("SalonID"))
                {
                    dgvKayitlar.Columns["SalonID"].HeaderText = "Salon No";
                }

                if (dgvKayitlar.Columns.Contains("Tarih"))
                {
                    dgvKayitlar.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }

                if (dgvKayitlar.Columns.Contains("BiletFiyatı"))
                {
                    dgvKayitlar.Columns["BiletFiyatı"].HeaderText = "Bilet Fiyatı (TL)";
                    dgvKayitlar.Columns["BiletFiyatı"].DefaultCellStyle.Format = "N2";
                }

                dgvKayitlar.ClearSelection();
                dgvKayitlar.CurrentCell = null;
                _yukleniyor = false;

                _seciliEtkinlikID = 0;
                DurumYaz(tablo.Rows.Count + " etkinlik listelendi.", false);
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

            _seciliEtkinlikID = Convert.ToInt32(satir.Cells["EtkinlikID"].Value);
            cmbOyun.SelectedValue = Convert.ToInt32(satir.Cells["OyunID"].Value);
            cmbSalon.SelectedValue = Convert.ToInt32(satir.Cells["SalonID"].Value);

            DateTime tarih;
            if (DateTime.TryParse(Metin(satir.Cells["Tarih"].Value), out tarih))
            {
                dtpTarih.Value = tarih;
            }

            decimal fiyat;
            if (decimal.TryParse(Metin(satir.Cells["BiletFiyatı"].Value), out fiyat))
            {
                numBiletFiyati.Value = fiyat;
            }

            DurumYaz("Seçilen etkinlik no: " + _seciliEtkinlikID, false);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_EtkinlikEkle",
                    VeriErisim.Parametre("@OyunID", SqlDbType.Int, Secenekler.SeciliID(cmbOyun)),
                    VeriErisim.Parametre("@SalonID", SqlDbType.Int, Secenekler.SeciliID(cmbSalon)),
                    VeriErisim.Parametre("@Tarih", SqlDbType.DateTime2, dtpTarih.Value),
                    VeriErisim.Parametre("@BiletFiyati", SqlDbType.Decimal, numBiletFiyati.Value));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Yeni etkinlik eklendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliEtkinlikID == 0)
            {
                Uyari("Güncellemek için önce listeden bir etkinlik seçin.");
                return;
            }

            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_EtkinlikGuncelle",
                    VeriErisim.Parametre("@EtkinlikID", SqlDbType.Int, _seciliEtkinlikID),
                    VeriErisim.Parametre("@OyunID", SqlDbType.Int, Secenekler.SeciliID(cmbOyun)),
                    VeriErisim.Parametre("@SalonID", SqlDbType.Int, Secenekler.SeciliID(cmbSalon)),
                    VeriErisim.Parametre("@Tarih", SqlDbType.DateTime2, dtpTarih.Value),
                    VeriErisim.Parametre("@BiletFiyatı", SqlDbType.Decimal, numBiletFiyati.Value));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Etkinlik güncellendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliEtkinlikID == 0)
            {
                Uyari("Silmek için önce listeden bir etkinlik seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili etkinliği (no: " + _seciliEtkinlikID + ") silmek istiyor musunuz?\n\n" +
                "Etkinliğe bağlı biletler varsa silme işlemi engellenir.",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_EtkinlikSil",
                    VeriErisim.Parametre("@EtkinlikID", SqlDbType.Int, _seciliEtkinlikID));

                ListeyiYukle();
                FormuTemizle();
                DurumYaz("Etkinlik silindi.", true);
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
            _seciliEtkinlikID = 0;

            if (cmbOyun.Items.Count > 0)
            {
                cmbOyun.SelectedIndex = 0;
            }

            if (cmbSalon.Items.Count > 0)
            {
                cmbSalon.SelectedIndex = 0;
            }

            dtpTarih.Value = DateTime.Now;
            numBiletFiyati.Value = 0;

            _yukleniyor = true;
            dgvKayitlar.ClearSelection();
            dgvKayitlar.CurrentCell = null;
            _yukleniyor = false;

            cmbOyun.Focus();
        }

        private bool Dogrula()
        {
            if (Secenekler.SeciliID(cmbOyun) == 0)
            {
                Uyari("Lütfen bir oyun seçin.");
                cmbOyun.Focus();
                return false;
            }

            if (Secenekler.SeciliID(cmbSalon) == 0)
            {
                Uyari("Lütfen bir salon seçin.");
                cmbSalon.Focus();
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
