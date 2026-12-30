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
    public partial class Form6 : Form
    {
        private readonly string baglantiCumlesi = @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";

        public Form6()
        {
            InitializeComponent();
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList; 
            MahalleleriYukle();
        }

        private void MahalleleriYukle()
        {
            comboBox1.Items.Clear();

            string sorgu = "SELECT Mahalle FROM Adresler ORDER BY AdresID";   

            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))   
            using (SqlCommand cmd = new SqlCommand(sorgu, conn))    
            {
                conn.Open(); 
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["Mahalle"] != DBNull.Value)
                        {
                            comboBox1.Items.Add(reader["Mahalle"].ToString());
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text.Trim();
            string sifre = textBox2.Text;
            string adSoyad = textBox3.Text.Trim();
            string telefon = textBox4.Text.Trim();
            string adres = comboBox1.SelectedItem?.ToString()?.Trim() ?? string.Empty;
            string email = textBox5.Text.Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(adSoyad) ||
                string.IsNullOrWhiteSpace(telefon) ||
                string.IsNullOrWhiteSpace(adres) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Lütfen tüm alanları eksiksiz doldurun!",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    conn.Open();
                    string sorgu = @"INSERT INTO Musteriler (KullaniciAdi, Sifre, AdSoyad, Telefon, Email, Adres)
                                     VALUES (@kadi, @sifre, @adSoyad, @telefon, @email, @adres)";   

                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);   
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.Parameters.AddWithValue("@adSoyad", adSoyad);
                        cmd.Parameters.AddWithValue("@telefon", telefon);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@adres", adres);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Üye kaydınız başarıyla tamamlandı! Şimdi giriş yapabilirsiniz.",
                    "Kayıt Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Form1 f=new Form1();    
                f.Show();                
                this.Hide();             
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)    
            {
                MessageBox.Show(
                    "Bu kullanıcı adı zaten kayıtlı! Lütfen farklı bir kullanıcı adı seçin.",
                    "Kullanıcı Adı Mevcut",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                textBox1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kayıt sırasında hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        
        private void button2_Click(object sender, EventArgs e)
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

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistemden çıkılıyor...", "Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }
    }
}
