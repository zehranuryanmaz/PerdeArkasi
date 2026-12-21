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
            string baglantiAdresi = ConfigurationManager
                .ConnectionStrings["PerdeArkasiDB"].ConnectionString;

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string sorgu = @"
                SELECT
                (SELECT COUNT(*) FROM dbo.Oyunlar) AS OyunSayisi,
                (SELECT COUNT(*) FROM dbo.Oyuncular) AS OyuncuSayisi,
                (SELECT COUNT(*) FROM dbo.Etkinlikler) AS EtkinlikSayisi,
                (SELECT COUNT(*) FROM dbo.Biletler) AS BiletSayisi";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            lblOyunSayi.Text = okuyucu["OyunSayisi"].ToString();
                            lblOyuncuSayi.Text = okuyucu["OyuncuSayisi"].ToString();
                            lblEtkinlikSayi.Text = okuyucu["EtkinlikSayisi"].ToString();
                            lblBiletSayi.Text = okuyucu["BiletSayisi"].ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dashboard verileri yüklenemedi: " + ex.Message);
                }
            }
        }
        private void YaklasanEtkinlikleriGetir()
        {
            string baglantiAdresi = ConfigurationManager
                .ConnectionStrings["PerdeArkasiDB"].ConnectionString;

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();

                    string sorgu = @"
                SELECT
                    O.OyunAdi,
                    S.SalonAdi,
                    E.Tarih,
                    E.[BiletFiyatı]
                FROM dbo.Etkinlikler E
                INNER JOIN dbo.Oyunlar O ON E.OyunID = O.OyunID
                INNER JOIN dbo.Salonlar S ON E.SalonID = S.SalonID
                WHERE E.Tarih >= CAST(GETDATE() AS DATE)
                ORDER BY E.Tarih ASC";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    using (SqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        dgvYaklasanEtkinlikler.Rows.Clear();

                        while (okuyucu.Read())
                        {
                            dgvYaklasanEtkinlikler.Rows.Add(
                                okuyucu["OyunAdi"].ToString(),
                                okuyucu["SalonAdi"].ToString(),
                                Convert.ToDateTime(okuyucu["Tarih"]).ToString("dd.MM.yyyy"),
                                okuyucu["BiletFiyatı"].ToString() + " ₺"
                            );
                        }
                    }
                    dgvYaklasanEtkinlikler.ClearSelection();
                    dgvYaklasanEtkinlikler.CurrentCell = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Etkinlikler yüklenemedi: " + ex.Message);
                }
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
