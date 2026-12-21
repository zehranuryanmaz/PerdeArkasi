using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmGiris : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public frmGiris()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Yuvarlatilmis koseler
            Tasarim.Yuvarlat(pnlDisKart, 16);
            Tasarim.Yuvarlat(pnlBordo, 12);
            Tasarim.Yuvarlat(pnlBeyaz, 10);
            Tasarim.Yuvarlat(btnGiris, 8);

            // Kutularin icindeki soluk ornek yazilar
            // (wParam = 1 -> alan odaktayken de gorunur)
            SendMessage(txtKullaniciAdi.Handle, EM_SETCUEBANNER, (IntPtr)1, "Yönetici kullanıcı adı");
            SendMessage(txtSifre.Handle, EM_SETCUEBANNER, (IntPtr)1, "••••••••••");

            txtKullaniciAdi.Select();
        }

        private void pnlDisKart_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlDisKart, Color.FromArgb(231, 219, 198), 16, 1f);
        }

        private void pnlKullaniciKutu_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlKullaniciKutu, Color.FromArgb(218, 211, 202), 8, 1f);
        }

        private void pnlSifreKutu_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, pnlSifreKutu, Color.FromArgb(218, 211, 202), 8, 1f);
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            GirisYap();
        }

        private void GirisYap()
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi.Length == 0)
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }

            if (sifre.Length == 0)
            {
                MessageBox.Show("Şifre boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Focus();
                return;
            }

            btnGiris.Enabled = false;

            try
            {
                string baglantiAdresi = ConfigurationManager
                    .ConnectionStrings["PerdeArkasiDB"].ConnectionString;

                using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
                using (SqlCommand komut = new SqlCommand("dbo.sp_YoneticiGiris", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.Add("@KullaniciAdi", SqlDbType.NVarChar, 50).Value = kullaniciAdi;
                    komut.Parameters.Add("@Sifre", SqlDbType.NVarChar, 100).Value = sifre;

                    baglanti.Open();

                    object sonuc = komut.ExecuteScalar();

                    if (sonuc != null && sonuc != DBNull.Value)
                    {
                        // Bilgiler dogru: ana sayfaya gecis
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                        txtSifre.Clear();
                        txtSifre.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message, "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGiris.Enabled = true;
            }
        }
    }
}
