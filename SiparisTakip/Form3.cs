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

    public partial class Form3 : Form
    {
        private readonly string baglantiCumlesi = @"Server=(local)\SQLEXPRESS;Database=KuryeTakip;Trusted_Connection=True;TrustServerCertificate=True;";
        private readonly string aktifPersonelAd;

        public Form3(string personelAd)
        {
            InitializeComponent();
            aktifPersonelAd = string.IsNullOrWhiteSpace(personelAd) ? "Bilinmiyor" : personelAd;
            label2.Text = aktifPersonelAd;
        }

     
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                   $"Yönlendiriliyorsunuz.",
                   "Lütfen Bekleyin.",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information
               );


            Form4 form4 = new Form4(aktifPersonelAd);
            form4.Show();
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
