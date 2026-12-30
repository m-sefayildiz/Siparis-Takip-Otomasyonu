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
    public partial class Form8 : Form
    {
        private readonly string baglantiCumlesi = @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";
        private readonly string hedefTablo; 
        public Form8(string hedefTablo)
        {
            InitializeComponent();
  
           

        }

        private void Form8_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            string kullaniciAdi = textBox1.Text.Trim();
            string telefon = textBox2.Text.Trim();
            string yeniSifre = textBox3.Text;
            string yeniSifreTekrar = textBox4.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(telefon) ||
                string.IsNullOrWhiteSpace(yeniSifre) ||
                string.IsNullOrWhiteSpace(yeniSifreTekrar))
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                MessageBox.Show("Girdiğiniz yeni şifreler birbiriyle uyuşmuyor!", "Şifre Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox4.Clear();
                textBox4.Focus();
                return;
            }

            string tablo = hedefTablo == "Personeller" ? "Personeller" : "Musteriler";
            string sorgu = $"UPDATE {tablo} SET Sifre = @yeniSifre WHERE KullaniciAdi = @kadi AND Telefon = @telefon";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@yeniSifre", yeniSifre);
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@telefon", telefon);

                        int etkilenenSatir = cmd.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show("Kimlik doğrulandı ve şifreniz başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Form1 form1 = new Form1();
                            form1.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya kayıtlı telefon numarası hatalı! Bilgilerinizi kontrol edip tekrar deneyin.", "Doğrulama Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox2.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           MessageBox.Show($"Yönlendiriliyorsunuz.", "Lütfen Bekleyin",
           MessageBoxButtons.OK,
           MessageBoxIcon.Information);
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
