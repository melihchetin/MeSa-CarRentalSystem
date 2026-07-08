using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class CezaForm : Form
    {
        private readonly CezaDAL _cezaDAL;

        public CezaForm()
        {
            InitializeComponent();
            _cezaDAL = new CezaDAL();
        }

        private void CezaForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvData.DataSource = _cezaDAL.TumunuGetirDataTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
