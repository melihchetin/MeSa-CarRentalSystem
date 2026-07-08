using System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class AracYonetimForm : Form
    {
        private readonly AracDAL _aracDAL;

        public AracYonetimForm()
        {
            InitializeComponent();
            _aracDAL = new AracDAL();
        }

        private void AracYonetimForm_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                dgvAraclar.DataSource = _aracDAL.TumunuGetirDataTable();
                if (dgvAraclar.Columns["Id"] != null) dgvAraclar.Columns["Id"].Visible = false;
                if (dgvAraclar.Columns["MarkaId"] != null) dgvAraclar.Columns["MarkaId"].Visible = false;
                if (dgvAraclar.Columns["ModelId"] != null) dgvAraclar.Columns["ModelId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvAraclar.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvAraclar.SelectedRows[0].Cells["Id"].Value);
                DialogResult result = MessageBox.Show("Seçili aracı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _aracDAL.Sil(id);
                        MessageBox.Show("Araç başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        VerileriYukle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir araç seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
