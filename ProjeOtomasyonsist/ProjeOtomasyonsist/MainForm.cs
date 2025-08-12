using System;
using System.Windows.Forms;

namespace ProjeOtomasyonsist
{
    public partial class MainForm : Form
    {
        private string kullaniciRolu;

        public MainForm(string rol)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            kullaniciRolu = rol;

            lblRol.Text = rol.ToUpper();

            if (rol.ToLower() == "admin")
            {
                btnSil.Visible = true;
                btnRapor.Visible = true;
            }
            else
            {
                btnSil.Visible = false;
                btnRapor.Visible = false;
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            this.Hide();
            ekleForm form = new ekleForm();
            form.FormClosed += (s, args) => this.Show();
            form.Show();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            this.Hide();
            ListeleForm listeleForm = new ListeleForm();
            listeleForm.FormClosed += (s, args) => this.Show();
            listeleForm.Show();


        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            this.Hide();
            SilFormcs SilForm = new SilFormcs();
            SilForm.FormClosed += (s, args) => this.Show();
            SilForm.Show();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            this.Hide();
            RaporlaForm RaporlaForm = new RaporlaForm();
            RaporlaForm.FormClosed += (s, args) => this.Show();
            RaporlaForm.Show();
        }
    }
}
