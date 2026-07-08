using System;
using System.Drawing;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;

namespace AracKiralamaSistemi.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly DashboardDAL _dashboardDAL;

        public DashboardForm()
        {
            InitializeComponent();
            _dashboardDAL = new DashboardDAL();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                pnlCards.Controls.Clear();

                AddCard("Toplam Araç", _dashboardDAL.GetToplamAracSayisi().ToString(), Color.SteelBlue);
                AddCard("Müsait Araç", _dashboardDAL.GetMusaitAracSayisi().ToString(), Color.MediumSeaGreen);
                AddCard("Kirada Araç", _dashboardDAL.GetKiradakiAracSayisi().ToString(), Color.Goldenrod);
                AddCard("Bakımda Araç", _dashboardDAL.GetBakimdakiAracSayisi().ToString(), Color.IndianRed);
                AddCard("Aktif Kiralamalar", _dashboardDAL.GetAktifKiralamaSayisi().ToString(), Color.DarkSlateBlue);
                AddCard("Bugünkü Kiralama", _dashboardDAL.GetGunlukKiralamaSayisi().ToString(), Color.Teal);
                AddCard("Bugünkü Gelir", _dashboardDAL.GetGunlukGelir().ToString("C2"), Color.ForestGreen);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard verileri yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void AddCard(string title, string value, Color color)
        {
            Panel card = new Panel
            {
                Size = new Size(220, 120),
                BackColor = Color.White,
                Margin = new Padding(15)
            };

            Panel sidePanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = color
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.Gray,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(20, 50),
                AutoSize = true
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Controls.Add(sidePanel);

            pnlCards.Controls.Add(card);
        }
    }
}
