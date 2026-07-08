using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class BakimForm : Form
    {
        private readonly BakimDAL _bakimDAL;

        public BakimForm()
        {
            InitializeComponent();
            _bakimDAL = new BakimDAL();
        }

        private void BakimForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvData.DataSource = _bakimDAL.TumunuGetirDataTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
