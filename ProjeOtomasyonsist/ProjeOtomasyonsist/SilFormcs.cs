using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ProjeOtomasyonsist
{
    public partial class SilFormcs : Form
    {
        public SilFormcs()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.Load += SilFormcs_Load;
        }
        private void SilFormcs_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void buttongeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (listView2.SelectedItems.Count > 0)
                {
                    ListViewItem secilenItem = listView2.SelectedItems[0];
                    string secilenProjeAdi = secilenItem.SubItems[0].Text;

                    string dosyaYolu = Path.Combine(Application.StartupPath, "basvurular.csv");

                    if (File.Exists(dosyaYolu))
                    {
                        string[] satirlar = File.ReadAllLines(dosyaYolu);

                        List<string> yeniSatirlar = new List<string>();
                        yeniSatirlar.Add(satirlar[0]);

                        for (int i = 1; i < satirlar.Length; i++)
                        {
                            string[] veriler = satirlar[i].Split(',');
                            if (veriler[0] != secilenProjeAdi)
                            {
                                yeniSatirlar.Add(satirlar[i]);
                            }
                        }

                        File.WriteAllLines(dosyaYolu, yeniSatirlar.ToArray());

                        listView2.Items.Remove(secilenItem);

                        MessageBox.Show("Başvuru silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Dosya bulunamadı. Lütfen dosya yolunu kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    LoadData();
                }
                else
                {
                    MessageBox.Show("Lütfen silmek için bir başvuru seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                string dosyaYolu = Path.Combine(Application.StartupPath, "basvurular.csv");

                if (File.Exists(dosyaYolu))
                {
                    string[] satirlar = File.ReadAllLines(dosyaYolu);

                    listView2.Items.Clear();

                    string[] basliklar = satirlar[0].Split(',');
                    listView2.Columns.Clear();
                    foreach (string baslik in basliklar)
                    {
                        listView2.Columns.Add(baslik);
                    }

                    for (int i = 1; i < satirlar.Length; i++)
                    {
                        string[] veriler = satirlar[i].Split(',');
                        ListViewItem item = new ListViewItem(veriler);
                        listView2.Items.Add(item);
                    }
                }
                else
                {
                    MessageBox.Show("Dosya bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Veri Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
