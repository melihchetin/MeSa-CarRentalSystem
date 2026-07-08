using System;
using System.Drawing;
using System.Windows.Forms;
using AracKiralamaSistemi.Helpers;

namespace AracKiralamaSistemi.Forms
{
    public partial class MainForm : Form
    {
        private Button currentButton;
        private Form activeForm;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (SessionService.CurrentUser != null)
            {
                lblKullaniciBilgi.Text = $"{SessionService.CurrentUser.AdSoyad} ({SessionService.CurrentUser.Rol})";
                YetkilendirmeKontrol();
            }

            // İlk açılışta Dashboard formunu yükle
            OpenChildForm(new DashboardForm(), btnDashboard);
        }

        private void YetkilendirmeKontrol()
        {
            var rol = SessionService.CurrentUser.Rol;
            
            if (rol == "Operatör")
            {
                btnRaporlar.Visible = false;
                btnOdemeler.Visible = false;
            }
            else if (rol == "Muhasebe")
            {
                btnAraclar.Visible = false;
                btnBakimlar.Visible = false;
                btnKiralamalar.Visible = false;
            }
            else if (rol == "Kiralama Personeli")
            {
                btnAraclar.Visible = false;
                btnRaporlar.Visible = false;
                btnBakimlar.Visible = false;
                btnCezalar.Visible = false;
            }
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton();
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = Color.FromArgb(51, 63, 75);
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
                    lblSayfaBasligi.Text = currentButton.Text;
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in pnlMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button) && previousBtn.Name != "btnCikis")
                {
                    previousBtn.BackColor = Color.FromArgb(41, 53, 65);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                }
            }
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            ActivateButton(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.pnlContent.Controls.Add(childForm);
            this.pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DashboardForm(), sender);
        }

        private void btnAraclar_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AracYonetimForm(), sender);
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            OpenChildForm(new MusteriYonetimForm(), sender);
        }

        private void btnKiralamalar_Click(object sender, EventArgs e)
        {
            OpenChildForm(new KiralamaForm(), sender);
        }

        private void btnOdemeler_Click(object sender, EventArgs e)
        {
            OpenChildForm(new OdemeForm(), sender);
        }

        private void btnBakimlar_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BakimForm(), sender);
        }

        private void btnCezalar_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CezaForm(), sender);
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            OpenChildForm(new RaporForm(), sender);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                LogService.LogInfo($"{SessionService.CurrentUser.KullaniciAdi} sistemden çıkış yaptı.");
                SessionService.Logout();
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.ShowDialog();
                this.Close();
            }
        }
    }
}
