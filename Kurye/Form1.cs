using Kurye;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Kurye
{
    public partial class Form1 : Form
    {
        private readonly string baglantiCumlesi = @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";
        
        public Form1()
        {
            InitializeComponent();
        }

        private void müsteriGiris(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();

            string sifre = textBox2.Text;
            if (string.IsNullOrWhiteSpace(kullaniciAdi) && string.IsNullOrWhiteSpace(sifre))   
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(kullaniciAdi))  
            {
                MessageBox.Show("Lütfen kullanıcı adı alanını boş bırakmayın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(sifre))

            {
                MessageBox.Show("Lütfen şifre alanını boş bırakmayın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            try

            {

                using (SqlConnection conn = new SqlConnection(baglantiCumlesi)) 

                {

                    conn.Open(); 

                    string sorgu = "SELECT Sifre FROM Musteriler WHERE KullaniciAdi = @kadi"; 
                    

                    using (SqlCommand cmd = new SqlCommand(sorgu, conn)) 

                    {
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        object sonuc = cmd.ExecuteScalar();  

                        if (sonuc == null)
                        {
                            MessageBox.Show(
                            "Başarısız giriş! Üye değilsiniz, lütfen üye olunuz.",
                            "Başarısız Giriş",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                            );

                            textBox2.Clear();

                            Form6 uyeForm = new Form6();
                            uyeForm.Show();
                            this.Hide();
                            return;
                        }

                        if (sonuc.ToString() != sifre)
                        {
                            MessageBox.Show("Hatalı giriş yaptınız, lütfen tekrar deneyiniz.",
                            "Hatalı Şifre",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                            );
                            textBox2.Clear();
                            textBox2.Focus();
                            return;

                        }
                    }
                }


                MessageBox.Show($"{kullaniciAdi} değerli müşterimiz, sistemimize hoş geldiniz.",
                "Hoş Geldiniz",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information

                );

                Form2 menuForm = new Form2(kullaniciAdi);
                menuForm.FormClosed += (s, args) => Application.Exit();
                menuForm.Show();
                this.Hide();
            }

            catch (Exception ex)

            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void PersonelGiris(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox3.Text;

            string sifre = textBox4.Text;

            if (string.IsNullOrEmpty(kullaniciAdi) && string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                textBox3.Focus();
                return;
            }

            if (string.IsNullOrEmpty(kullaniciAdi))
            {
                MessageBox.Show("Lütfen kullanıcı adı alanını boş bırakmayın.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                textBox3.Focus();
                return;
            }

            if (string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen şifre alanını boş bırakmayın.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    string sorgu = "SELECT COUNT(*) FROM Personeller WHERE KullaniciAdi = @kadi AND Sifre = @sifre";
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        int kayitSayisi = (int)cmd.ExecuteScalar();

                        if (kayitSayisi > 0)
                        {
                            MessageBox.Show($"Sayın {kullaniciAdi}, Personel Panel Sistemimize hoş geldiniz.",
                            "Giriş Başarılı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                            );

                            string girenPersonel = kullaniciAdi; 
                            Form3 form3 = new Form3(girenPersonel);
                            form3.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Hatalı giriş yaptınız, lütfen tekrar deneyiniz.", "Hatalı Giriş",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            textBox4.Clear();
                            textBox4.Focus();
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void sistemcikisp(object sender, EventArgs e)
        {
            MessageBox.Show("Sistemden çıkılıyor...", "Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        private void üyeOl(object sender, EventArgs e)
        {
            MessageBox.Show($"Yönlendiriliyorsunuz.", "Lütfen Bekleyin",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information);

            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        
 
      
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void sifreDegistirm(object sender, EventArgs e)
        {
            MessageBox.Show($"Yönlendiriliyorsunuz.", "Lütfen Bekleyin",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information);
            Form8 sifreForm = new Form8("Musteriler");
            sifreForm.Show();
            this.Hide();
        }

       

        private void sistemdencikism(object sender, EventArgs e)
        {
            MessageBox.Show("Sistemden çıkılıyor...", "Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }

        private void sifreDegistirp(object sender, EventArgs e)
        {
            MessageBox.Show($"Yönlendiriliyorsunuz.", "Lütfen Bekleyin",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
            Form8 sifreForm = new Form8("Personeller");
            sifreForm.Show();
            this.Hide();

        }
    }
}
