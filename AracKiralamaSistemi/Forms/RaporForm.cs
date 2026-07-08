using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class RaporForm : Form
    {
        

        public RaporForm()
        {
            InitializeComponent();
            
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Load data
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
