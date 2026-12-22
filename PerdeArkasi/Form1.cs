using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmAnaSayfa : Form
    {
        /// <summary>
        /// "Cikis Yap" ile kapatildiysa true olur; giris ekranina donulmesi icin kullanilir.
        /// </summary>
        public bool CikisYapildi { get; private set; }

        public frmAnaSayfa()
        {
            InitializeComponent();

            // Baglanti kurulamazsa tek bir hata mesaji goster ve veri yuklemeyi deneme.
            // Baglanti basariliysa sessizce devam et.
            if (!VeritabaniBaglantisiKontrolEt())
            {
                return;
            }

            DashboardVerileriniGetir();
            YaklasanEtkinlikleriGetir();
        }

        private bool VeritabaniBaglantisiKontrolEt()
        {
            try
            {
                string baglantiAdresi = ConfigurationManager
                    .ConnectionStrings["PerdeArkasiDB"].ConnectionString;

                using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
                {
                    baglanti.Open();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanına bağlanılamadı: " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
        private void DashboardVerileriniGetir()
        {
            try
            {
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_AnaSayfaSayilari");

                if (tablo.Rows.Count > 0)
                {
                    DataRow satir = tablo.Rows[0];
                    lblOyunSayi.Text = satir["OyunSayisi"].ToString();
                    lblOyuncuSayi.Text = satir["OyuncuSayisi"].ToString();
                    lblEtkinlikSayi.Text = satir["EtkinlikSayisi"].ToString();
                    lblBiletSayi.Text = satir["BiletSayisi"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri yüklenemedi: " + VeriErisim.HataMesaji(ex));
            }
        }

        private void YaklasanEtkinlikleriGetir()
        {
            try
            {
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_YaklasanEtkinlikleriGetir");

                dgvYaklasanEtkinlikler.Rows.Clear();

                foreach (DataRow satir in tablo.Rows)
                {
                    dgvYaklasanEtkinlikler.Rows.Add(
                        satir["OyunAdi"].ToString(),
                        satir["SalonAdi"].ToString(),
                        Convert.ToDateTime(satir["Tarih"]).ToString("dd.MM.yyyy"),
                        satir["BiletFiyatı"].ToString() + " ₺"
                    );
                }

                dgvYaklasanEtkinlikler.ClearSelection();
                dgvYaklasanEtkinlikler.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Etkinlikler yüklenemedi: " + VeriErisim.HataMesaji(ex));
            }
        }

        /// <summary>
        /// Menu butonlarindan acilan yonetim ekranlarini ortak sekilde gosterir.
        /// </summary>
        private void FormAc(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }

            // Yonetim ekranindan donunce sayaclar ve yaklasan etkinlikler guncellensin.
            DashboardVerileriniGetir();
            YaklasanEtkinlikleriGetir();
        }

        private void btnOyunlar_Click(object sender, EventArgs e)
        {
            FormAc(new frmOyunlar());
        }

        private void btnSalonlar_Click(object sender, EventArgs e)
        {
            FormAc(new frmSalonlar());
        }

        private void btnOyuncular_Click(object sender, EventArgs e)
        {
            FormAc(new frmOyuncular());
        }

        private void btnEtkinlikler_Click(object sender, EventArgs e)
        {
            FormAc(new frmEtkinlikler());
        }

        private void btnSeyirciler_Click(object sender, EventArgs e)
        {
            FormAc(new frmSeyirciler());
        }

        private void btnBiletler_Click(object sender, EventArgs e)
        {
            FormAc(new frmBiletler());
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            FormAc(new frmRaporlar());
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(
                "Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                "Çıkış",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                CikisYapildi = true;
                Close();
            }
        }
    }
}
