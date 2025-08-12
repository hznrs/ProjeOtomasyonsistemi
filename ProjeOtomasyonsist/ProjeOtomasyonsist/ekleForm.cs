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
    public partial class ekleForm : Form
    {
        public ekleForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            cmbFonProgrami.DropDownStyle = ComboBoxStyle.DropDownList;

            string[] fonProgramlari = new string[] {
                "TÜBİTAK 1501", "TÜBİTAK 1001", "Horizon Europe", "KOSGEB", "AB Projesi"
            };
            cmbFonProgrami.Items.AddRange(fonProgramlari);
        }

        private void btnkayit_Click(object sender, EventArgs e)
        {
            string projeAdi = txtProjeAdi.Text.Trim();
            string cagriAdi = txtCagriAdi.Text.Trim();
            string fonProgrami = cmbFonProgrami.SelectedItem?.ToString() ?? "";
            decimal butce = nudButce.Value;
            string basvuruTarihi = dtpTarih.Value.ToShortDateString();

            if (string.IsNullOrWhiteSpace(projeAdi) ||
                string.IsNullOrWhiteSpace(cagriAdi) ||
                string.IsNullOrWhiteSpace(fonProgrami))
            {
                lblDurum.Text = "Lütfen tüm alanları doldurunuz.";
                lblDurum.ForeColor = Color.Red;
                return;
            }

            string yeniKayit = $"{projeAdi},{cagriAdi},{fonProgrami},{butce},{basvuruTarihi}";

            try
            {
                string dosyaYolu = Path.Combine(Application.StartupPath, "basvurular.csv");
                File.AppendAllText(dosyaYolu, yeniKayit + Environment.NewLine);

                lblDurum.Text = "Başvuru başarıyla kaydedildi.";
                lblDurum.ForeColor = Color.Green;

                txtProjeAdi.Clear();
                txtCagriAdi.Clear();
                cmbFonProgrami.SelectedIndex = -1;
                nudButce.Value = 0;
                dtpTarih.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}