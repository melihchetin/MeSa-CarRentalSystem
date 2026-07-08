using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class MusteriYonetimForm : Form
    {
        private readonly MusteriDAL _musteriDAL;

        public MusteriYonetimForm()
        {
            InitializeComponent();
            _musteriDAL = new MusteriDAL();
        }

        private void MusteriYonetimForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvData.DataSource = _musteriDAL.TumunuGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
