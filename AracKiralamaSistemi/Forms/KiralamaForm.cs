using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class KiralamaForm : Form
    {
        private readonly KiralamaDAL _kiralamaDAL;

        public KiralamaForm()
        {
            InitializeComponent();
            _kiralamaDAL = new KiralamaDAL();
        }

        private void KiralamaForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvData.DataSource = _kiralamaDAL.TumunuGetirDataTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
