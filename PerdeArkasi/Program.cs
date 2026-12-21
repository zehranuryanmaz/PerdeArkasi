using System;
using System.Windows.Forms;

namespace PerdeArkasi
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Akis: giris ekrani -> (dogru bilgi) ana sayfa -> (cikis) tekrar giris ekrani
            while (true)
            {
                using (frmGiris giris = new frmGiris())
                {
                    if (giris.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (frmAnaSayfa anaSayfa = new frmAnaSayfa())
                {
                    Application.Run(anaSayfa);

                    // Kullanici "Cikis Yap" ile ciktiysa giris ekranina don
                    if (!anaSayfa.CikisYapildi)
                    {
                        return;
                    }
                }
            }
        }
    }
}
