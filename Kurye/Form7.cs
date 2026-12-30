using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kurye
{
    public partial class Form7 : Form
    {
        private readonly int tutar;

      
        public Form7(int tutar)
        {
            InitializeComponent();
            this.tutar = tutar;
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            textBox1.Text = tutar.ToString();
            textBox1.ReadOnly = true;

            if (comboBox1.Items.Count == 0)
            {
                for (int ay = 1; ay <= 12; ay++)
                    comboBox1.Items.Add(ay.ToString("00"));
            }

            if (comboBox2.Items.Count == 0)
            {
                int yil = DateTime.Now.Year;
                for (int i = 0; i < 10; i++)
                    comboBox2.Items.Add((yil + i).ToString());
            }
        }

     

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
          
            string kartNo = new string(textBox2.Text.Where(char.IsDigit).ToArray());
            string kartSahibi = textBox3.Text.Trim();
            string ay = comboBox1.Text.Trim();
            string yil = comboBox2.Text.Trim();
            string cvc = new string(textBox4.Text.Where(char.IsDigit).ToArray());

            if (kartNo.Length < 4 || string.IsNullOrWhiteSpace(kartSahibi) ||
                string.IsNullOrWhiteSpace(ay) || string.IsNullOrWhiteSpace(yil) ||
                cvc.Length < 3)
            {
                MessageBox.Show(
                    "Lütfen kart bilgilerini eksiksiz ve doğru girin.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string sonDort = kartNo.Substring(kartNo.Length - 4);

            MessageBox.Show(
                $"Sonu {sonDort} olan kartınızdan {tutar} TL çekildi.",
                "Ödeme Onayı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        
   
        }
    }
}
