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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProjeOtomasyonsist
{
    public partial class ListeleForm : Form
    {
        public ListeleForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.Load += ListeleForm_Load;

            listView1.View = View.Details;
            listView1.Columns.Add("Proje Adı", 150);
            listView1.Columns.Add("Çağrı Adı", 150);
            listView1.Columns.Add("Fon Programı", 150);
            listView1.Columns.Add("Bütçe", 100);
            listView1.Columns.Add("Başvuru Tarihi", 150);
        }
        private void ListeleForm_Load(object sender, EventArgs e)
        {
            try
            {
                string dosyaYolu = Path.Combine(Application.StartupPath, "basvurular.csv");

                if (File.Exists(dosyaYolu))
                {
                    string[] satirlar = File.ReadAllLines(dosyaYolu);

                    string[] basliklar = satirlar[0].Split(',');
                    foreach (var baslik in basliklar)
                    {
                        listView1.Columns.Add(baslik.Trim());
                    }

                    // ListView'e verileri ekle
                    for (int i = 1; i < satirlar.Length; i++)
                    {
                        string[] veriler = satirlar[i].Split(',');
                        ListViewItem item = new ListViewItem(veriler);
                        listView1.Items.Add(item);
                    }
                }
                else
                {
                    MessageBox.Show("CSV dosyası bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Dosya Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


