using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class OdemeForm : Form
    {
        private readonly OdemeDAL _odemeDAL;

        public OdemeForm()
        {
            InitializeComponent();
            _odemeDAL = new OdemeDAL();
        }

        private void OdemeForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvData.DataSource = _odemeDAL.TumunuGetirDataTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
