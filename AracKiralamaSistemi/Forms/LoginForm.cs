using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;
using AracKiralamaSistemi.Helpers;

namespace AracKiralamaSistemi.Forms
{
    public partial class LoginForm : Form
    {
        private readonly KullaniciDAL _kullaniciDAL;

        public LoginForm()
        {
            InitializeComponent();
            _kullaniciDAL = new KullaniciDAL();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (System.IO.File.Exists("settings.txt"))
                {
                    var lines = System.IO.File.ReadAllLines("settings.txt");
                    if (lines.Length >= 2)
                    {
                        txtKullaniciAdi.Text = lines[0];
                        txtSifre.Text = lines[1];
                        chkBeniHatirla.Checked = true;
                    }
                }
            }
            catch { }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sifreHash = HashService.ComputeSha256Hash(sifre);
                var kullanici = _kullaniciDAL.GirisYap(kullaniciAdi, sifreHash);

                if (kullanici != null)
                {
                    SessionService.Login(kullanici);
                    LogService.LogInfo($"{kullaniciAdi} sisteme giriş yaptı.");

                    if (chkBeniHatirla.Checked)
                    {
                        System.IO.File.WriteAllLines("settings.txt", new[] { kullaniciAdi, sifre });
                    }
                    else
                    {
                        if (System.IO.File.Exists("settings.txt"))
                            System.IO.File.Delete("settings.txt");
                    }

                    MainForm mainForm = new MainForm();
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError("Giriş işlemi sırasında hata.", ex);
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
