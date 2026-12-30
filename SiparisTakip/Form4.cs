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

    public partial class Form4 : Form
    {
        private readonly string baglantiCumlesi =
            @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly string aktifPersonelAd;

        public Form4(string personelAd)
        {
            InitializeComponent();
            aktifPersonelAd = string.IsNullOrWhiteSpace(personelAd) ? "Bilinmiyor" : personelAd;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            KuryeleriListele();
            label2.Text = aktifPersonelAd;
        }

        private void KuryeleriListele()
        {
            try
            {
                string sorgu = "SELECT KuryeID, KuryeAd, Telefon, AktifMi FROM Kuryeler";

                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kuryeler listelenirken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kuryeAd = textBox1.Text.Trim();
            string telefon = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(kuryeAd) || string.IsNullOrWhiteSpace(telefon))
            {
                MessageBox.Show(
                    "Kurye adı ve telefon alanı boş olamaz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string sorgu = "INSERT INTO Kuryeler (KuryeAd, Telefon, AktifMi) VALUES (@KuryeAd, @Telefon, @AktifMi)";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@KuryeAd", kuryeAd);
                    cmd.Parameters.AddWithValue("@Telefon", telefon);
                    cmd.Parameters.AddWithValue("@AktifMi", true);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                textBox1.Clear();
                textBox2.Clear();
                KuryeleriListele();

                MessageBox.Show(
                    "Kurye başarıyla eklendi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kurye eklenirken hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string kuryeAd = textBox3.Text.Trim();

            if (string.IsNullOrWhiteSpace(kuryeAd))
            {
                MessageBox.Show(
                    "Silinecek kurye adını gir.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string sorgu = @"
        DELETE FROM Kuryeler WHERE KuryeAd = @KuryeAd;
        IF @@ROWCOUNT > 0
        BEGIN
            DECLARE @MaxId INT = ISNULL((SELECT MAX(KuryeID) FROM Kuryeler), 0);
            DBCC CHECKIDENT ('dbo.Kuryeler', RESEED, @MaxId);
        END";

            try
            {
                int etkilenenSatir;

                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.AddWithValue("@KuryeAd", kuryeAd);

                    conn.Open();
                    etkilenenSatir = cmd.ExecuteNonQuery();
                }

                if (etkilenenSatir == 0)
                {
                    MessageBox.Show(
                        "Bu isimde bir kurye bulunamadı.",
                        "Kayıt Yok",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                textBox3.Clear();
                KuryeleriListele();

                MessageBox.Show(
                    "Kurye silindi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kurye silinirken hata oluştu: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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


            Form3 form3 = new Form3(aktifPersonelAd);
            form3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistemden çıkılıyor...", "Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }
    }
}
