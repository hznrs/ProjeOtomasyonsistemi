using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeOtomasyonsist
{
    public partial class RaporlaForm : Form
    {
        public RaporlaForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.Load += RaporlaForm_Load;
        }

        private void RaporlaForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                string dosyaYolu = Path.Combine(Application.StartupPath, "basvurular.csv");

                if (File.Exists(dosyaYolu))
                {
                    string[] satirlar = File.ReadAllLines(dosyaYolu);

                    int basvuruSayisi = satirlar.Length - 1;

                    decimal toplamButce = satirlar.Skip(1)
                                                  .Sum(line =>
                                                  {
                                                      string[] veriler = line.Split(',');
                                                      return Convert.ToDecimal(veriler[3]);
                                                  });

                    label2.Text = $"Toplam Başvuru Sayısı: {basvuruSayisi}";
                    label3.Text = $"Toplam Bütçe: {toplamButce} ₺";
                }
                else
                {
                    MessageBox.Show("Dosya bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Veri Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
