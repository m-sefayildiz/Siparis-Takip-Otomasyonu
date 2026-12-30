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
    public partial class Form2 : Form
    {
        private readonly string baglantiCumlesi =
            @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";

        private Urunler seciliUrun;
        private Urunler sepettekiUrun;
        private bool sepetOnaylandi = false;

        private string atananKuryeAd = "";
        private string atananKuryeTelefon = "";
        private readonly Random rnd = new Random();

        private void RastgeleKuryeAta()
        {
            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
            {
                conn.Open();

                string secSorgu = @"
            SELECT TOP 1 KuryeID, KuryeAd, Telefon
            FROM Kuryeler
            WHERE AktifMi = 1
            ORDER BY NEWID()";

                int kuryeId = 0;

                using (SqlCommand cmd = new SqlCommand(secSorgu, conn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        kuryeId = Convert.ToInt32(dr["KuryeID"]);
                        atananKuryeAd = dr["KuryeAd"]?.ToString() ?? "";
                        atananKuryeTelefon = dr["Telefon"]?.ToString() ?? "";
                    }
                    else
                    {
                        MessageBox.Show("Şu an aktif kurye bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string guncelleSorgu = "UPDATE Kuryeler SET AktifMi = 0 WHERE KuryeID = @id";
                using (SqlCommand updateCmd = new SqlCommand(guncelleSorgu, conn))
                {
                    updateCmd.Parameters.AddWithValue("@id", kuryeId);
                    updateCmd.ExecuteNonQuery();
                }
            }
        }
        private readonly string aktifKullaniciAdi;

        public Form2(string kullaniciAdi) : this()
        {
            aktifKullaniciAdi = kullaniciAdi?.Trim() ?? string.Empty;
        }
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            TakipButonlariniGuncelle();
            label13.Text = "Sepet Boş";
        }

        private void UrunBilgiGoster()
        {
            if (seciliUrun == null)
                return;

            label8.Text = $"Ürün: {seciliUrun.UrunAdi}";
            label9.Text = $"İçerik: {seciliUrun.Icerik}";
            label10.Text = $"Tutar: {seciliUrun.Tutar} TL";
        }

        private void sprsVer1(object sender, EventArgs e)
        {
            seciliUrun = new Urun1();
            UrunBilgiGoster();
        }

        private void sprsVer2(object sender, EventArgs e)
        {
            seciliUrun = new Urun2();
            UrunBilgiGoster();
        }

        private void sprsVer3(object sender, EventArgs e)
        {
            seciliUrun = new Urun3();
            UrunBilgiGoster();
        }

        private void sprsVer4(object sender, EventArgs e)
        {
            seciliUrun = new Urun4();
            UrunBilgiGoster();
        }

        private void sprsVer5(object sender, EventArgs e)
        {
            seciliUrun = new Urun5();
            UrunBilgiGoster();
        }

        private void sprsVer6(object sender, EventArgs e)
        {
            seciliUrun = new Urun6();
            UrunBilgiGoster();
        }

        private void sepetiOnayla(object sender, EventArgs e)
        {
            if (sepettekiUrun == null)
            {
                MessageBox.Show(
                    "Sepetiniz boş. Lütfen önce sepete ürün ekleyiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (sepetOnaylandi)
            {
                MessageBox.Show(
                    "Siparişiniz zaten onaylandı.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            using (Form7 odemeFormu = new Form7(sepettekiUrun.Tutar))
            {
                MessageBox.Show(
                   $"Ödeme Ekranına Yönlendiriliyorsunuz.",
                   "Lütfen Bekleyin.",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information
               );

                if (odemeFormu.ShowDialog() == DialogResult.OK)
                {
                    RastgeleKuryeAta();
                    sepetOnaylandi = true;
                    TakipButonlariniGuncelle();
                }
            }
        }

        private void sepeteEkle(object sender, EventArgs e)
        {
            if (seciliUrun == null)
            {
                MessageBox.Show("Lütfen önce menüden bir ürün seçiniz (Sipariş Ver).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sepettekiUrun != null)
            {
                MessageBox.Show($"Sepetinizde zaten '{sepettekiUrun.UrunAdi}' bulunuyor. Tek seferde yalnızca 1 ürün sipariş edebilirsiniz.", "Sepet Dolu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            sepettekiUrun = seciliUrun;
            label13.Text = sepettekiUrun.UrunAdi;
            sepetOnaylandi = false;
            MessageBox.Show("Ürününüz sepete eklendi, lütfen onaylayınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TakipButonlariniGuncelle()
        {
            Button[] takipButonlari = { button2, button4, button6, button8, button10, button12 };

            foreach (Button btn in takipButonlari)
            {
                btn.BackColor = Color.LightGray;
                btn.ForeColor = Color.DimGray;
            }

            if (sepetOnaylandi && sepettekiUrun != null)
            {
                if (sepettekiUrun is Urun1) AktifStilVer(button2);
                else if (sepettekiUrun is Urun2) AktifStilVer(button4);
                else if (sepettekiUrun is Urun3) AktifStilVer(button6);
                else if (sepettekiUrun is Urun4) AktifStilVer(button8);
                else if (sepettekiUrun is Urun5) AktifStilVer(button10);
                else if (sepettekiUrun is Urun6) AktifStilVer(button12);
            }
        }

        private void AktifStilVer(Button btn)
        {
            btn.BackColor = Color.SeaGreen;
            btn.ForeColor = Color.White;
        }

        private Rota MusteriRotasiHesapla()
        {
            string musteriAdresi = string.Empty;

            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
            {
                conn.Open();

                if (!string.IsNullOrWhiteSpace(aktifKullaniciAdi))
                {
                    const string kullaniciSorgu = "SELECT TOP 1 Adres FROM Musteriler WHERE KullaniciAdi = @kadi";
                    using (SqlCommand cmd = new SqlCommand(kullaniciSorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@kadi", aktifKullaniciAdi);
                        musteriAdresi = cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                    }
                }

                if (string.IsNullOrWhiteSpace(musteriAdresi))
                {
                    const string yedekSorgu = "SELECT TOP 1 Adres FROM Musteriler ORDER BY MusteriID DESC";
                    using (SqlCommand cmd = new SqlCommand(yedekSorgu, conn))
                    {
                        musteriAdresi = cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                    }
                }
            }

            Rota rota = Rota.MahalleRotasiOlustur(musteriAdresi);
            rota.Hesapla();
            return rota;
        }

        private void SiparisTakipKontrol(Type beklenenUrunTipi)
        {
            if (!sepetOnaylandi || sepettekiUrun == null)
            {
                MessageBox.Show("Lütfen sepetinize ürün ekleyin ve onaylayın.", "Erişim Engellendi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sepettekiUrun.GetType() != beklenenUrunTipi)
            {
                MessageBox.Show("Bu ürün için aktif siparişiniz bulunmuyor. Sadece " +
                    $"{sepettekiUrun.UrunAdi} siparişini takip edebilirsiniz.", "Yanlış Ürün",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Rota rota = MusteriRotasiHesapla();
            Form5 takipFormu = new Form5(rota, sepettekiUrun, aktifKullaniciAdi, atananKuryeAd, atananKuryeTelefon);
            takipFormu.Show();
            this.Hide();
        }

        private void sprsTkp1(object sender, EventArgs e)
        {
            SiparisTakipKontrol(typeof(Urun1));
        }

        private void sprsTkp2(object sender, EventArgs e)
        {
            SiparisTakipKontrol(typeof(Urun2));
        }

        private void sprsTkp3(object sender, EventArgs e)
        {
            SiparisTakipKontrol(typeof(Urun3));
        }

        private void sprsTkp4(object sender, EventArgs e)
        {
            SiparisTakipKontrol(typeof(Urun4));
        }

        private void sprsTkp5(object sender, EventArgs e)
        {
            SiparisTakipKontrol(typeof(Urun5));
        }

        private void sprsTkp6(object sender, EventArgs e)
        {
            SiparisTakipKontrol(typeof(Urun6));
        }

        private void sistemdenCik(object sender, EventArgs e)
        {
            MessageBox.Show("Sistemden çıkılıyor...", "Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        private void sepettenCikar(object sender, EventArgs e)
        {
            if (sepetOnaylandi)
            {
                MessageBox.Show(
                    "Daha önce sipariş verdiniz ve onayladınız. Onaylanmış sipariş sepetten çıkarılamaz.",
                    "İşlem Engellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (sepettekiUrun == null)
            {
                MessageBox.Show(
                    "Sepette çıkarılacak hiçbir ürün bulunamıyor. Lütfen önce sepete ürün ekleyin.",
                    "Sepet Boş",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string cikarilanUrunAdi = sepettekiUrun.UrunAdi;
            sepettekiUrun = null;
            label13.Text = "Sepet Boş";
            sepetOnaylandi = false;

            label8.Text = "Ürün:";
            label9.Text = "İçerik:";
            label10.Text = "Tutar:";

            TakipButonlariniGuncelle();

            MessageBox.Show(
                $"'{cikarilanUrunAdi}' sepetten çıkarıldı.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void button17_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                  $"Yönlendiriliyorsunuz.",
                  "Lütfen Bekleyin.",
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Information
              );


            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}


