using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmBiletler : Form
    {
        private int _seciliBiletID = 0;
        private bool _yukleniyor = false;

        public frmBiletler()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            Tasarim.Yuvarlat(pnlForm, 10);
            Tasarim.Yuvarlat(pnlGrid, 10);
            Tasarim.Yuvarlat(pnlLog, 10);
            Tasarim.Yuvarlat(btnEkle, 8);
            Tasarim.Yuvarlat(btnGuncelle, 8);
            Tasarim.Yuvarlat(btnSil, 8);
            Tasarim.Yuvarlat(btnTemizle, 8);
            Tasarim.Yuvarlat(btnYenile, 8);
            Tasarim.Yuvarlat(btnLogYenile, 8);
            Tasarim.GridBicimle(dgvKayitlar);
            Tasarim.GridBicimle(dgvLoglar);

            cmbDurum.SelectedIndex = 0;

            SecenekleriYukle();
            ListeyiYukle();
            LoglariYukle();
        }

        private void pnlForm_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlForm, Color.FromArgb(218, 211, 202), 10, 1f);
        }

        private void pnlGrid_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlGrid, Color.FromArgb(218, 211, 202), 10, 1f);
        }

        private void pnlLog_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlLog, Color.FromArgb(218, 211, 202), 10, 1f);
        }

        /// <summary>
        /// Etkinlik ve seyirci combo kutularini ilgili listeleme prosedurleriyle doldurur.
        /// </summary>
        private void SecenekleriYukle()
        {
            try
            {
                DataTable etkinlikler = VeriErisim.TabloGetir("dbo.sp_EtkinlikleriListele");
                DataTable oyunlar = VeriErisim.TabloGetir("dbo.sp_OyunlariListele");
                DataTable salonlar = VeriErisim.TabloGetir("dbo.sp_SalonlariListele");

                Dictionary<int, string> oyunAdlari = new Dictionary<int, string>();
                foreach (DataRow satir in oyunlar.Rows)
                {
                    oyunAdlari[Convert.ToInt32(satir["OyunID"])] = Metin(satir["OyunAdi"]);
                }

                Dictionary<int, string> salonAdlari = new Dictionary<int, string>();
                foreach (DataRow satir in salonlar.Rows)
                {
                    salonAdlari[Convert.ToInt32(satir["SalonID"])] = Metin(satir["SalonAdi"]);
                }

                DataTable etkinlikSecenekleri = Secenekler.YeniTablo();

                foreach (DataRow satir in etkinlikler.Rows)
                {
                    int etkinlikID = Convert.ToInt32(satir["EtkinlikID"]);
                    int oyunID = Convert.ToInt32(satir["OyunID"]);
                    int salonID = Convert.ToInt32(satir["SalonID"]);

                    string oyunAdi = oyunAdlari.ContainsKey(oyunID) ? oyunAdlari[oyunID] : "Oyun #" + oyunID;
                    string salonAdi = salonAdlari.ContainsKey(salonID) ? salonAdlari[salonID] : "Salon #" + salonID;

                    DateTime tarih;
                    string tarihMetni = DateTime.TryParse(Metin(satir["Tarih"]), out tarih)
                        ? tarih.ToString("dd.MM.yyyy HH:mm")
                        : Metin(satir["Tarih"]);

                    Secenekler.Ekle(etkinlikSecenekleri, etkinlikID,
                        oyunAdi + " | " + salonAdi + " | " + tarihMetni);
                }

                Secenekler.Bagla(cmbEtkinlik, etkinlikSecenekleri);

                DataTable seyirciler = VeriErisim.TabloGetir("dbo.sp_SeyircileriListele");
                DataTable seyirciSecenekleri = Secenekler.YeniTablo();

                foreach (DataRow satir in seyirciler.Rows)
                {
                    Secenekler.Ekle(seyirciSecenekleri,
                        Convert.ToInt32(satir["SeyirciID"]),
                        Metin(satir["Ad"]) + " " + Metin(satir["Soyad"]));
                }

                Secenekler.Bagla(cmbSeyirci, seyirciSecenekleri);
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
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_BiletleriListele");

                _yukleniyor = true;
                dgvKayitlar.DataSource = tablo;

                if (dgvKayitlar.Columns.Contains("BiletID"))
                {
                    dgvKayitlar.Columns["BiletID"].HeaderText = "Bilet No";
                }

                if (dgvKayitlar.Columns.Contains("EtkinlikID"))
                {
                    dgvKayitlar.Columns["EtkinlikID"].HeaderText = "Etkinlik No";
                }

                if (dgvKayitlar.Columns.Contains("SeyirciID"))
                {
                    dgvKayitlar.Columns["SeyirciID"].HeaderText = "Seyirci No";
                }

                if (dgvKayitlar.Columns.Contains("SiraNo"))
                {
                    dgvKayitlar.Columns["SiraNo"].HeaderText = "Sıra No";
                }

                if (dgvKayitlar.Columns.Contains("KoltukNo"))
                {
                    dgvKayitlar.Columns["KoltukNo"].HeaderText = "Koltuk No";
                }

                if (dgvKayitlar.Columns.Contains("SatisTarihi"))
                {
                    dgvKayitlar.Columns["SatisTarihi"].HeaderText = "Satış Tarihi";
                    dgvKayitlar.Columns["SatisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }

                dgvKayitlar.ClearSelection();
                dgvKayitlar.CurrentCell = null;
                _yukleniyor = false;

                _seciliBiletID = 0;
                MesajYaz(tablo.Rows.Count + " bilet listelendi.", false);
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                HataGoster(ex);
            }
        }

        /// <summary>
        /// Trigger tarafindan yazilan BiletSatisLoglari kayitlarini listeler.
        /// </summary>
        private void LoglariYukle()
        {
            try
            {
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_BiletSatisLoglariniListele");

                dgvLoglar.DataSource = tablo;

                if (dgvLoglar.Columns.Contains("LogID"))
                {
                    dgvLoglar.Columns["LogID"].HeaderText = "Log No";
                }

                if (dgvLoglar.Columns.Contains("BiletID"))
                {
                    dgvLoglar.Columns["BiletID"].HeaderText = "Bilet No";
                }

                if (dgvLoglar.Columns.Contains("EtkinlikID"))
                {
                    dgvLoglar.Columns["EtkinlikID"].HeaderText = "Etkinlik No";
                }

                if (dgvLoglar.Columns.Contains("SeyirciID"))
                {
                    dgvLoglar.Columns["SeyirciID"].HeaderText = "Seyirci No";
                }

                if (dgvLoglar.Columns.Contains("SatisTarihi"))
                {
                    dgvLoglar.Columns["SatisTarihi"].HeaderText = "Satış Tarihi";
                    dgvLoglar.Columns["SatisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }

                if (dgvLoglar.Columns.Contains("KayitTarihi"))
                {
                    dgvLoglar.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
                    dgvLoglar.Columns["KayitTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
                }

                if (dgvLoglar.Columns.Contains("IslemTuru"))
                {
                    dgvLoglar.Columns["IslemTuru"].HeaderText = "İşlem Türü";
                }

                dgvLoglar.ClearSelection();
                dgvLoglar.CurrentCell = null;

                lblLogBaslik.Text = "BiletSatisLoglari - Trigger Kayıtları (" + tablo.Rows.Count + ")";
            }
            catch (Exception ex)
            {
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

            _seciliBiletID = Convert.ToInt32(satir.Cells["BiletID"].Value);
            cmbEtkinlik.SelectedValue = Convert.ToInt32(satir.Cells["EtkinlikID"].Value);
            cmbSeyirci.SelectedValue = Convert.ToInt32(satir.Cells["SeyirciID"].Value);

            numSira.Value = Sayi(satir.Cells["SiraNo"].Value, 1, numSira.Minimum, numSira.Maximum);
            numKoltuk.Value = Sayi(satir.Cells["KoltukNo"].Value, 1, numKoltuk.Minimum, numKoltuk.Maximum);

            DateTime satisTarihi;
            if (DateTime.TryParse(Metin(satir.Cells["SatisTarihi"].Value), out satisTarihi))
            {
                dtpSatisTarihi.Value = satisTarihi;
            }

            string durum = Metin(satir.Cells["Durum"].Value);

            if (!cmbDurum.Items.Contains(durum))
            {
                cmbDurum.Items.Add(durum);
            }

            cmbDurum.SelectedItem = durum;

            MesajYaz("Seçilen bilet no: " + _seciliBiletID, false);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_BiletEkle",
                    VeriErisim.Parametre("@EtkinlikID", SqlDbType.Int, Secenekler.SeciliID(cmbEtkinlik)),
                    VeriErisim.Parametre("@SeyirciID", SqlDbType.Int, Secenekler.SeciliID(cmbSeyirci)),
                    VeriErisim.Parametre("@SiraNo", SqlDbType.Int, (int)numSira.Value),
                    VeriErisim.Parametre("@KoltukNo", SqlDbType.Int, (int)numKoltuk.Value),
                    VeriErisim.Parametre("@SatisTarihi", SqlDbType.DateTime2, dtpSatisTarihi.Value),
                    VeriErisim.Parametre("@Durum", SqlDbType.NVarChar, cmbDurum.Text));

                ListeyiYukle();
                LoglariYukle();
                FormuTemizle();
                MesajYaz("Bilet eklendi; satış logu trigger ile oluşturuldu.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliBiletID == 0)
            {
                Uyari("Güncellemek için önce listeden bir bilet seçin.");
                return;
            }

            if (!Dogrula())
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_BiletGuncelle",
                    VeriErisim.Parametre("@BiletID", SqlDbType.Int, _seciliBiletID),
                    VeriErisim.Parametre("@EtkinlikID", SqlDbType.Int, Secenekler.SeciliID(cmbEtkinlik)),
                    VeriErisim.Parametre("@SeyirciID", SqlDbType.Int, Secenekler.SeciliID(cmbSeyirci)),
                    VeriErisim.Parametre("@SiraNo", SqlDbType.Int, (int)numSira.Value),
                    VeriErisim.Parametre("@KoltukNo", SqlDbType.Int, (int)numKoltuk.Value),
                    VeriErisim.Parametre("@SatisTarihi", SqlDbType.DateTime2, dtpSatisTarihi.Value),
                    VeriErisim.Parametre("@Durum", SqlDbType.NVarChar, cmbDurum.Text));

                ListeyiYukle();
                LoglariYukle();
                FormuTemizle();
                MesajYaz("Bilet güncellendi.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliBiletID == 0)
            {
                Uyari("Silmek için önce listeden bir bilet seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bilet no " + _seciliBiletID + " silinecek. Silme işlemi " +
                "trg_BiletSilmeLogu ile log tablosuna yazılacak.\n\nDevam edilsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                VeriErisim.Calistir("dbo.sp_BiletSil",
                    VeriErisim.Parametre("@BiletID", SqlDbType.Int, _seciliBiletID));

                ListeyiYukle();
                LoglariYukle();
                FormuTemizle();
                MesajYaz("Bilet silindi; silme logu trigger ile oluşturuldu.", true);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            MesajYaz("Form temizlendi.", false);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            ListeyiYukle();
            LoglariYukle();
            FormuTemizle();
        }

        private void btnLogYenile_Click(object sender, EventArgs e)
        {
            LoglariYukle();
            MesajYaz("Log kayıtları yenilendi.", true);
        }

        private void FormuTemizle()
        {
            _seciliBiletID = 0;

            if (cmbEtkinlik.Items.Count > 0)
            {
                cmbEtkinlik.SelectedIndex = 0;
            }

            if (cmbSeyirci.Items.Count > 0)
            {
                cmbSeyirci.SelectedIndex = 0;
            }

            numSira.Value = 1;
            numKoltuk.Value = 1;
            dtpSatisTarihi.Value = DateTime.Now;

            if (cmbDurum.Items.Count > 0)
            {
                cmbDurum.SelectedIndex = 0;
            }

            _yukleniyor = true;
            dgvKayitlar.ClearSelection();
            dgvKayitlar.CurrentCell = null;
            _yukleniyor = false;

            cmbEtkinlik.Focus();
        }

        private bool Dogrula()
        {
            if (cmbEtkinlik.Items.Count == 0)
            {
                Uyari("Önce Etkinlikler ekranından bir etkinlik ekleyin.");
                return false;
            }

            if (Secenekler.SeciliID(cmbEtkinlik) == 0)
            {
                Uyari("Lütfen bir etkinlik seçin.");
                cmbEtkinlik.Focus();
                return false;
            }

            if (cmbSeyirci.Items.Count == 0)
            {
                Uyari("Önce Seyirciler ekranından bir seyirci ekleyin.");
                return false;
            }

            if (Secenekler.SeciliID(cmbSeyirci) == 0)
            {
                Uyari("Lütfen bir seyirci seçin.");
                cmbSeyirci.Focus();
                return false;
            }

            if (cmbDurum.SelectedIndex < 0)
            {
                Uyari("Lütfen bilet durumunu seçin.");
                cmbDurum.Focus();
                return false;
            }

            return true;
        }

        private static string Metin(object deger)
        {
            return (deger == null || deger == DBNull.Value) ? string.Empty : Convert.ToString(deger);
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
            MesajYaz("İşlem başarısız.", false);
            lblMesaj.ForeColor = Color.FromArgb(150, 38, 49);

            MessageBox.Show(VeriErisim.HataMesaji(ex), "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MesajYaz(string mesaj, bool basarili)
        {
            lblMesaj.ForeColor = basarili
                ? Color.FromArgb(35, 120, 70)
                : Color.FromArgb(120, 110, 105);

            lblMesaj.Text = mesaj;
        }
    }
}
