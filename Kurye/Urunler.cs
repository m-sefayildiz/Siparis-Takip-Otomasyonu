using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
namespace Kurye
{

   
    public class Urunler
    {
        protected static readonly string baglantiCumlesi =
           @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";

        private string urunAdi;
        private string icerik;
        private int tutar;

        public string UrunAdi
        {
            get 
            { 
                return urunAdi;
            }
            protected set 
            {
                urunAdi = value;
            }
        }

        public string Icerik
        {
            get 
            {
                return icerik;
            }
            protected set 
            { 
                icerik = value;
            }
        }

        public int Tutar
        {
            get 
            {
                return tutar;
            }
            protected set
            {
                if (value > 0)
                    tutar = value;
            }
        }

        protected void VeritabanindanYukle(string kampanyaAdi)
        {
            string sorgu = @"
                SELECT TOP 1 Urun_Adi, Urun_Bilgi, Urun_Fiyat
                FROM Urunler
                WHERE Urun_Adi = @UrunAdi";

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@UrunAdi", kampanyaAdi);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    if (okuyucu.Read())
                    {
                        UrunAdi = okuyucu["Urun_Adi"]?.ToString() ?? string.Empty;
                        Icerik = okuyucu["Urun_Bilgi"]?.ToString() ?? string.Empty;

                        if (okuyucu["Urun_Fiyat"] != DBNull.Value)
                        {
                            decimal fiyatDecimal = Convert.ToDecimal(okuyucu["Urun_Fiyat"]);
                            Tutar = Convert.ToInt32(Math.Round(fiyatDecimal));
                        }
                    }
                }
            }
        }
    }

    public class Urun1 : Urunler
    {
        public Urun1()
        {
            VeritabanindanYukle("Kampanya1");
        }
    }

    public class Urun2 : Urunler
    {
        public Urun2()
        {
            VeritabanindanYukle("Kampanya2");
        }
    }

    public class Urun3 : Urunler
    {
        public Urun3()
        {
            VeritabanindanYukle("Kampanya3");
        }
    }

    public class Urun4 : Urunler
    {
        public Urun4()
        {
            VeritabanindanYukle("Kampanya4");
        }
    }

    public class Urun5 : Urunler
    {
        public Urun5()
        {
            VeritabanindanYukle("Kampanya5");
        }
    }

    public class Urun6 : Urunler
    {
        public Urun6()
        {
            VeritabanindanYukle("Kampanya6");
        }
    }
}
