using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PerdeArkasi
{
    public partial class frmRaporlar : Form
    {
        private class RaporTanimi
        {
            public string Baslik;
            public string Aciklama;
            public string Prosedur;
            public int ParametreTuru; // 0: yok, 1: tarih araligi, 2: seyirci
        }

        private class SeyirciOgesi
        {
            public int SeyirciID;
            public string Gosterim;

            public override string ToString()
            {
                return Gosterim;
            }
        }

        private readonly RaporTanimi[] _raporlar = new RaporTanimi[]
        {
            new RaporTanimi
            {
                Baslik = "En Çok Bilet Satılan Oyunlar",
                Aciklama = "Oyun bazında satılan bilet sayısı (JOIN · GROUP BY · COUNT) — dbo.sp_RaporEnCokBiletSatilanOyunlar",
                Prosedur = "dbo.sp_RaporEnCokBiletSatilanOyunlar",
                ParametreTuru = 0
            },
            new RaporTanimi
            {
                Baslik = "Etkinlik Bazında Bilet Sayısı ve Gelir",
                Aciklama = "Etkinlik bazında satılan bilet ve toplam gelir (JOIN · GROUP BY · SUM) — dbo.sp_RaporEtkinlikBazindaGelir",
                Prosedur = "dbo.sp_RaporEtkinlikBazindaGelir",
                ParametreTuru = 0
            },
            new RaporTanimi
            {
                Baslik = "Oyun–Oyuncu Kadro Listesi",
                Aciklama = "Oyunlar ve kadrolarındaki oyuncular (JOIN) — dbo.sp_RaporOyunOyuncuKadrosu",
                Prosedur = "dbo.sp_RaporOyunOyuncuKadrosu",
                ParametreTuru = 0
            },
            new RaporTanimi
            {
                Baslik = "Salon Doluluk Oranı",
                Aciklama = "Kapasiteye göre satılan bilet oranı (JOIN · GROUP BY · CAST) — dbo.sp_RaporSalonDolulukOrani",
                Prosedur = "dbo.sp_RaporSalonDolulukOrani",
                ParametreTuru = 0
            },
            new RaporTanimi
            {
                Baslik = "Tarih Aralığındaki Etkinlikler",
                Aciklama = "Seçilen tarih aralığındaki etkinlikler (JOIN · WHERE) — dbo.sp_RaporTarihAraligindakiEtkinlikler(@BaslangicTarihi, @BitisTarihi)",
                Prosedur = "dbo.sp_RaporTarihAraligindakiEtkinlikler",
                ParametreTuru = 1
            },
            new RaporTanimi
            {
                Baslik = "Seyirci Bilet Geçmişi",
                Aciklama = "Seçilen seyircinin biletleri (JOIN · WHERE · ORDER BY) — dbo.sp_RaporSeyirciBiletGecmisi(@SeyirciID)",
                Prosedur = "dbo.sp_RaporSeyirciBiletGecmisi",
                ParametreTuru = 2
            }
        };

        private Button[] _raporButonlari;
        private int _seciliRapor = 0;

        public frmRaporlar()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            _raporButonlari = new Button[] { btnRapor1, btnRapor2, btnRapor3, btnRapor4, btnRapor5, btnRapor6 };

            Tasarim.Yuvarlat(pnlRaporlar, 10);
            Tasarim.Yuvarlat(pnlUst, 10);
            Tasarim.Yuvarlat(pnlGrid, 10);
            Tasarim.Yuvarlat(btnGetir, 8);

            foreach (Button buton in _raporButonlari)
            {
                Tasarim.Yuvarlat(buton, 8);
            }

            Tasarim.GridBicimle(dgvRapor);

            dtpBaslangic.Value = new DateTime(2027, 1, 1);
            dtpBitis.Value = new DateTime(2027, 1, 31);

            SeyircileriYukle();
            RaporSec(0);
        }

        private void pnl_Paint(object sender, PaintEventArgs e)
        {
            Tasarim.KenarlikCiz(e.Graphics, (Control)sender, Color.FromArgb(218, 211, 202), 10, 1f);
        }

        private void SeyircileriYukle()
        {
            try
            {
                DataTable tablo = VeriErisim.TabloGetir("dbo.sp_SeyircileriListele");
                List<SeyirciOgesi> liste = new List<SeyirciOgesi>();

                foreach (DataRow satir in tablo.Rows)
                {
                    int id = Convert.ToInt32(satir["SeyirciID"]);
                    string ad = Metin(satir["Ad"]);
                    string soyad = Metin(satir["Soyad"]);

                    liste.Add(new SeyirciOgesi
                    {
                        SeyirciID = id,
                        Gosterim = (ad + " " + soyad).Trim() + " (#" + id + ")"
                    });
                }

                liste.Sort(delegate(SeyirciOgesi a, SeyirciOgesi b)
                {
                    return string.Compare(a.Gosterim, b.Gosterim, StringComparison.CurrentCultureIgnoreCase);
                });

                cmbSeyirci.DataSource = liste;
                cmbSeyirci.DisplayMember = "Gosterim";
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            Button buton = sender as Button;
            int sira;

            if (buton != null && buton.Tag != null && int.TryParse(buton.Tag.ToString(), out sira))
            {
                RaporSec(sira);
            }
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void RaporSec(int sira)
        {
            if (sira < 0 || sira >= _raporlar.Length)
            {
                return;
            }

            _seciliRapor = sira;

            for (int i = 0; i < _raporButonlari.Length; i++)
            {
                Button buton = _raporButonlari[i];
                bool secili = (i == sira);

                buton.BackColor = secili ? Color.FromArgb(84, 21, 47) : Color.White;
                buton.ForeColor = secili ? Color.White : Color.FromArgb(51, 51, 51);
                buton.FlatAppearance.BorderColor = secili ? Color.FromArgb(84, 21, 47) : Color.FromArgb(218, 211, 202);
                buton.FlatAppearance.MouseOverBackColor = secili ? Color.FromArgb(113, 51, 77) : Color.FromArgb(245, 235, 240);
                buton.FlatAppearance.MouseDownBackColor = secili ? Color.FromArgb(60, 12, 32) : Color.FromArgb(232, 215, 222);
            }

            RaporTanimi tanim = _raporlar[sira];
            lblRaporBaslik.Text = tanim.Baslik;
            lblRaporAciklama.Text = tanim.Aciklama;

            pnlTarih.Visible = (tanim.ParametreTuru == 1);
            pnlSeyirci.Visible = (tanim.ParametreTuru == 2);
            lblParametreYok.Visible = (tanim.ParametreTuru == 0);

            RaporuGetir();
        }

        private void RaporuGetir()
        {
            RaporTanimi tanim = _raporlar[_seciliRapor];

            try
            {
                DataTable tablo;

                if (tanim.ParametreTuru == 1)
                {
                    if (dtpBitis.Value.Date < dtpBaslangic.Value.Date)
                    {
                        Uyari("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                        return;
                    }

                    tablo = VeriErisim.TabloGetir(tanim.Prosedur,
                        VeriErisim.Parametre("@BaslangicTarihi", SqlDbType.DateTime, dtpBaslangic.Value.Date),
                        VeriErisim.Parametre("@BitisTarihi", SqlDbType.DateTime, dtpBitis.Value.Date.AddDays(1)));
                }
                else if (tanim.ParametreTuru == 2)
                {
                    SeyirciOgesi secili = cmbSeyirci.SelectedItem as SeyirciOgesi;

                    if (secili == null)
                    {
                        Uyari("Lütfen bir seyirci seçin.");
                        return;
                    }

                    tablo = VeriErisim.TabloGetir(tanim.Prosedur,
                        VeriErisim.Parametre("@SeyirciID", SqlDbType.Int, secili.SeyirciID));
                }
                else
                {
                    tablo = VeriErisim.TabloGetir(tanim.Prosedur);
                }

                GridiDoldur(tablo);
            }
            catch (Exception ex)
            {
                HataGoster(ex);
            }
        }

        private void GridiDoldur(DataTable tablo)
        {
            dgvRapor.DataSource = null;
            dgvRapor.DataSource = tablo;

            foreach (DataGridViewColumn kolon in dgvRapor.Columns)
            {
                string ad = kolon.Name;
                kolon.HeaderText = BaslikMetni(ad);
                kolon.FillWeight = Agirlik(ad);

                Type tip = kolon.ValueType;

                if (tip == typeof(DateTime) || tip == typeof(DateTime?))
                {
                    kolon.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                }
                else if (ad == "BiletFiyatı" || ad == "ToplamGelir")
                {
                    kolon.DefaultCellStyle.Format = "#,##0.00 '₺'";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (ad == "DolulukOrani")
                {
                    kolon.DefaultCellStyle.Format = "#,##0.00' %'";
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (tip == typeof(int) || tip == typeof(long) || tip == typeof(decimal) || tip == typeof(double))
                {
                    kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            dgvRapor.ClearSelection();
            dgvRapor.CurrentCell = null;

            lblDurum.ForeColor = Color.FromArgb(120, 110, 105);
            lblDurum.Text = tablo.Rows.Count + " satır listelendi · " + DateTime.Now.ToString("HH:mm:ss");
        }

        private static string BaslikMetni(string kolon)
        {
            switch (kolon)
            {
                case "OyunAdi": return "Oyun Adı";
                case "SatilanBiletSayisi": return "Satılan Bilet Sayısı";
                case "EtkinlikID": return "Etkinlik No";
                case "BiletFiyatı": return "Bilet Fiyatı";
                case "ToplamGelir": return "Toplam Gelir";
                case "OyuncuID": return "Oyuncu No";
                case "Ad": return "Ad";
                case "Soyad": return "Soyad";
                case "Telefon": return "Telefon";
                case "SalonAdi": return "Salon Adı";
                case "Kapasite": return "Kapasite";
                case "DolulukOrani": return "Doluluk Oranı (%)";
                case "Tarih": return "Tarih";
                case "SeyirciID": return "Seyirci No";
                case "BiletID": return "Bilet No";
                case "SiraNo": return "Sıra No";
                case "KoltukNo": return "Koltuk No";
                case "SatisTarihi": return "Satış Tarihi";
                case "Durum": return "Durum";
                default: return kolon;
            }
        }

        private static float Agirlik(string kolon)
        {
            switch (kolon)
            {
                case "OyunAdi": return 135f;
                case "SalonAdi": return 115f;
                case "Ad": return 75f;
                case "Soyad": return 80f;
                case "Telefon": return 95f;
                case "Tarih": return 112f;
                case "SatisTarihi": return 150f;
                case "Durum": return 66f;
                case "ToplamGelir": return 88f;
                case "BiletFiyatı": return 78f;
                case "SatilanBiletSayisi": return 88f;
                case "DolulukOrani": return 85f;
                case "Kapasite": return 64f;
                case "EtkinlikID": return 62f;
                case "OyuncuID": return 62f;
                case "SeyirciID": return 62f;
                case "BiletID": return 56f;
                case "SiraNo": return 56f;
                case "KoltukNo": return 62f;
                default: return 80f;
            }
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
            lblDurum.Text = "Rapor getirilemedi.";
            MessageBox.Show(VeriErisim.HataMesaji(ex), "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
