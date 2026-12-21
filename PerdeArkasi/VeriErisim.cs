using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PerdeArkasi
{
    /// <summary>
    /// Tum formlarin veritabani islemleri bu sinif uzerinden yapilir.
    /// Butun islemler stored procedure cagrisi seklinde gerceklestirilir.
    /// </summary>
    internal static class VeriErisim
    {
        private static string BaglantiAdresi
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["PerdeArkasiDB"].ConnectionString;
            }
        }

        public static SqlConnection BaglantiAc()
        {
            SqlConnection baglanti = new SqlConnection(BaglantiAdresi);
            baglanti.Open();
            return baglanti;
        }

        /// <summary>
        /// Listeleme prosedurunu calistirip sonucu DataTable olarak dondurur.
        /// </summary>
        public static DataTable TabloGetir(string prosedur, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAc())
            using (SqlCommand komut = new SqlCommand(prosedur, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;

                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (SqlDataAdapter adaptor = new SqlDataAdapter(komut))
                {
                    DataTable tablo = new DataTable();
                    adaptor.Fill(tablo);
                    return tablo;
                }
            }
        }

        /// <summary>
        /// Ekle / guncelle / sil prosedurunu calistirir, etkilenen satir sayisini dondurur.
        /// </summary>
        public static int Calistir(string prosedur, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAc())
            using (SqlCommand komut = new SqlCommand(prosedur, baglanti))
            {
                komut.CommandType = CommandType.StoredProcedure;

                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                return komut.ExecuteNonQuery();
            }
        }

        public static SqlParameter Parametre(string ad, SqlDbType tip, object deger)
        {
            return new SqlParameter(ad, tip)
            {
                Value = (deger == null ? DBNull.Value : deger)
            };
        }

        /// <summary>
        /// Kullaniciya gosterilecek anlasilir hata mesajini uretir.
        /// </summary>
        public static string HataMesaji(Exception hata)
        {
            SqlException sqlHata = hata as SqlException;

            if (sqlHata != null)
            {
                switch (sqlHata.Number)
                {
                    case 547:
                        return "Bu kayıt başka tablolarda kullanıldığı için silinemez.\n\n" +
                               "Önce ona bağlı kayıtları (oyuncu, etkinlik, bilet vb.) silmelisiniz.";
                    case 2601:
                    case 2627:
                        return "Bu kayıt zaten mevcut. Aynı değere sahip ikinci bir kayıt eklenemez.";
                    case 515:
                        return "Zorunlu alanlardan biri boş bırakılmış.";
                    case 8152:
                    case 2628:
                        return "Girilen metin izin verilen uzunluğu aşıyor.";
                    case 245:
                    case 8114:
                        return "Girilen değer beklenen türde değil (sayı alanına metin girilmiş olabilir).";
                    case 208:
                        return "Veritabanı nesnesi bulunamadı. Kurulum script'lerinin çalıştırıldığını kontrol edin.";
                }

                return "Veritabanı hatası (" + sqlHata.Number + "): " + sqlHata.Message;
            }

            return "Beklenmeyen hata: " + hata.Message;
        }
    }
}
