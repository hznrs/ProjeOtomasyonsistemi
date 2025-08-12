using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ProjeOtomasyonsist
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Kullanıcı adı ve şifre boş bırakılamaz!";
                lblStatus.ForeColor = Color.Red;
                lblStatus.Visible = true;
                return;
            }

            try
            {
                if (!File.Exists("kullanicilar.csv"))
                {
                    MessageBox.Show("kullanicilar.csv dosyası bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string[] lines = File.ReadAllLines("kullanicilar.csv");
                bool girisBasarili = false;
                string girisRol = "";

                foreach (string line in lines.Skip(1))
                {
                    string[] parca = line.Split(',');
                    if (parca.Length >= 3 &&
                        txtUsername.Text == parca[0].Trim() &&
                        txtPassword.Text == parca[1].Trim())
                    {
                        girisBasarili = true;
                        girisRol = parca[2].Trim();
                        break;
                    }
                }

                if (girisBasarili)
                {
                    MainForm main = new MainForm(girisRol);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    lblStatus.Text = "❌ Kullanıcı adı veya şifre hatalı.";
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Dosya Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
