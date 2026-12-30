using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Kurye
{
    public partial class Form5 : Form
    {
        private readonly string baglantiCumlesi =
            @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly Rota gelenRota;
        private readonly Urunler secilenUrun;
        private readonly string kullaniciAdi;
        private readonly string kuryeAd;
        private readonly string kuryeTelefon;

        private System.Windows.Forms.Timer teslimatTimer;
        private int ilerleme = 0;
        private bool sureYariyaIndi = false;

        private bool kuryeAktifEdildi=false;

        public Form5(
            Rota rota,
            Urunler urun = null,
            string aktifKullaniciAdi = "",
            string atananKuryeAd = "",
            string atananKuryeTelefon = "")
        {
            InitializeComponent();
            gelenRota = rota;
            secilenUrun = urun;
            kullaniciAdi = aktifKullaniciAdi ?? "";
            kuryeAd = atananKuryeAd ?? "";
            kuryeTelefon = atananKuryeTelefon ?? "";
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            if (gelenRota != null)
            {
                gelenRota.Hesapla();
                label15.Text = gelenRota.GercekRota;
                label21.Text = $"{gelenRota.TahminiSureDakika} dk";
                label26.Text = gelenRota.TrafikDurumu();
            }

            label13.Text = kuryeAd;
            label14.Text = kuryeTelefon;

            if (secilenUrun != null)
            {
                label9.Text = secilenUrun.UrunAdi;
                label8.Text = secilenUrun.Icerik;
                label7.Text = $"{secilenUrun.Tutar} TL";
            }

            label22.Text = string.IsNullOrWhiteSpace(kuryeAd) ? "Kurye Bekleniyor" : "Yola Çıktı";
            MusteriBilgileriniYukle();

            string baslangicMahalle = gelenRota?.IsletmeAdresi ?? "İşletme Mahallesi";
            label22.Text = $"Yola Çıktı ({baslangicMahalle})";

            if (gelenRota != null)
                label21.Text = $"{gelenRota.TahminiSureDakika} dk";

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            teslimatTimer = new System.Windows.Forms.Timer();
            teslimatTimer.Interval = 300;
            teslimatTimer.Tick += TeslimatTimer_Tick;
            teslimatTimer.Start();
        }

        private void TeslimatTimer_Tick(object sender, EventArgs e)
        {
            if (ilerleme < 100)
            {
                ilerleme += 2;
                progressBar1.Value = Math.Min(ilerleme, 100);

                if (ilerleme >= 50 && !sureYariyaIndi)
                {
                    sureYariyaIndi = true;
                    label22.Text = "Siparişiniz Neredeyse Gelecek (C Mahallesi)";

                    double yariSure = gelenRota != null
                        ? Math.Round(gelenRota.TahminiSureDakika / 2.0, 1)
                        : 0;
                    label21.Text = $"{yariSure} dk";
                }
            }
            else
            {
                teslimatTimer.Stop();

                string hedefMahalle = !string.IsNullOrWhiteSpace(gelenRota?.HedefMahalle)
                    ? gelenRota.HedefMahalle
                    : label6.Text;

                label22.Text = $"Teslim Edildi ({hedefMahalle})";
                label21.Text = "0 dk";

                if (kuryeAktifEdildi && !string.IsNullOrWhiteSpace(kuryeAd))
                {
                    using (var conn = new SqlConnection(baglantiCumlesi))
                    using (var cmd = new SqlCommand("UPDATE Kuryeler SET AktifMi=1 WHERE" +
                        "KuryeAd = @ad", conn))
                    {

                        cmd.Parameters.AddWithValue("@ad", kuryeAd);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    kuryeAktifEdildi = true;

                }
                
            }
        }

        private void MusteriBilgileriniYukle()
        {
            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
            {
                conn.Open();

                string sorgu = string.IsNullOrWhiteSpace(kullaniciAdi)
                    ? "SELECT TOP 1 KullaniciAdi, Telefon, Adres FROM Musteriler ORDER BY MusteriID DESC"
                    : "SELECT TOP 1 KullaniciAdi, Telefon, Adres FROM Musteriler WHERE KullaniciAdi = @kadi";

                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    if (!string.IsNullOrWhiteSpace(kullaniciAdi))
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            label4.Text = dr["KullaniciAdi"]?.ToString() ?? "";
                            label5.Text = dr["Telefon"]?.ToString() ?? "";
                            label6.Text = dr["Adres"]?.ToString() ?? "";
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            $"Yönlendiriliyorsunuz.",
            "Lütfen Bekleyin.",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );


            teslimatTimer?.Stop();
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            teslimatTimer?.Stop();
            MessageBox.Show("Sistemden çıkılıyor...", "Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }
    }
}