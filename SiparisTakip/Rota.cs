using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
namespace Kurye
{
    public interface IRotaHesaplanabilir
    {
        void Hesapla();
    }

    public abstract class Rota : IRotaHesaplanabilir
    {
        protected static readonly string baglantiCumlesi =
            @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";

        private string isletmeAdresi;
        private string sabitRota;
        private string hedefMahalle;
        private string gercekRota;
        private double sabitMesafeKm;
        private double mahalleMesafeKm;
        private double toplamMesafeKm;
        private double hizKmSaat;
        private double tahminiSureDakika;

        public string IsletmeAdresi
        {
            get { return isletmeAdresi; }
            protected set { isletmeAdresi = value; }
        }

        public string SabitRota
        {
            get { return sabitRota; }
            protected set { sabitRota = value; }
        }

        public string HedefMahalle
        {
            get { return hedefMahalle; }
            protected set { hedefMahalle = value; }
        }

        public string GercekRota
        {
            get { return gercekRota; }
            protected set { gercekRota = value; }
        }

        public double SabitMesafeKm
        {
            get { return sabitMesafeKm; }
            protected set { sabitMesafeKm = value >= 0 ? value : 0; }
        }

        public double MahalleMesafeKm
        {
            get { return mahalleMesafeKm; }
            protected set { mahalleMesafeKm = value >= 0 ? value : 0; }
        }

        public double ToplamMesafeKm
        {
            get { return toplamMesafeKm; }
            protected set { toplamMesafeKm = value >= 0 ? value : 0; }
        }

        public double HizKmSaat
        {
            get { return hizKmSaat; }
            protected set { hizKmSaat = value > 0 ? value : 30.0; }
        }

        public double TahminiSureDakika
        {
            get { return tahminiSureDakika; }
            protected set { tahminiSureDakika = value >= 0 ? value : 0; }
        }

        protected Rota(string hedefMahalle, double mahalleMesafeKm, double hizKmSaat = 30.0)
        {
            IsletmeAdresi = "İşletme Mahallesi";
            SabitRota = "İşletme Mahallesi - A Mahallesi "+
                "- B Mahallesi - C Mahallesi";
            SabitMesafeKm = 6.0;
            HedefMahalle = hedefMahalle;
            MahalleMesafeKm = mahalleMesafeKm;
            HizKmSaat = hizKmSaat;
            GercekRota = string.Empty;
            ToplamMesafeKm = 0;
            TahminiSureDakika = 0;
        }

        public virtual void Hesapla()
        {
            GercekRota = $"{SabitRota} - {HedefMahalle}";
            ToplamMesafeKm = Math.Round(SabitMesafeKm + MahalleMesafeKm, 2);
            TahminiSureDakika = Math.Round((ToplamMesafeKm / HizKmSaat) * 60.0, 1);
        }

        public abstract string TrafikDurumu();
       

        public static Rota MahalleRotasiOlustur(string mahalleAdi)
        {
            if (mahalleAdi == null)
            {
                return null;
            }

            switch (mahalleAdi.Trim())
            {
                case "Moda Mahallesi":
                    return new ModaMahallesiRota();
                case "Fatih Mahallesi":
                    return new FatihMahallesiRota();
                case "Cihangir Mahallesi":
                    return new CihangirMahallesiRota();
                case "Feneryolu Mahallesi":
                    return new FeneryoluMahallesiRota();
                case "Göztepe Mahallesi":
                    return new GoztepeMahallesiRota();
                case "Bebek Mahallesi":
                    return new BebekMahallesiRota();
                default:
                    return null;
            }
        }
    }

    

    public class ModaMahallesiRota : Rota
    {
        public ModaMahallesiRota() : base("Moda Mahallesi", 2.4) { }
        
        public override string TrafikDurumu()
        {
            return "Normal Trafik";
        }
    }



    public class FatihMahallesiRota : Rota
    {
        public FatihMahallesiRota() : base("Fatih Mahallesi", 4.8) { }

        public override string TrafikDurumu()
        {
            return "Orta Trafik";
        }

    }

    public class CihangirMahallesiRota : Rota
    {
        public CihangirMahallesiRota() : base("Cihangir Mahallesi", 3.9) { }

        public override string TrafikDurumu()
        {
            return "Dar Sokak/Orta Trafik";
        }

    }

    public class FeneryoluMahallesiRota : Rota
    {
        public FeneryoluMahallesiRota() : base("Feneryolu Mahallesi", 3.1) { }

        public override string TrafikDurumu()
        {
            return "Normal Trafik";
        }

    }

    public class GoztepeMahallesiRota : Rota
    {
        public GoztepeMahallesiRota() : base("Göztepe Mahallesi", 4.2) { }

        public override string TrafikDurumu()
        {
            return "Yogun Saatlerde Yavaş Trafik";
        }

    }

    public class BebekMahallesiRota : Rota
    {
        public BebekMahallesiRota() : base("Bebek Mahallesi", 6.5) { }

        public override string TrafikDurumu()
        {
            return "Yoğun Trafik";
        }

    }
}
