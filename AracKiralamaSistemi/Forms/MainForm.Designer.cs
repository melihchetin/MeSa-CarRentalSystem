namespace AracKiralamaSistemi.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnCezalar = new System.Windows.Forms.Button();
            this.btnBakimlar = new System.Windows.Forms.Button();
            this.btnOdemeler = new System.Windows.Forms.Button();
            this.btnKiralamalar = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnAraclar = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblKullaniciBilgi = new System.Windows.Forms.Label();
            this.lblSayfaBasligi = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(53)))), ((int)(((byte)(65)))));
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Controls.Add(this.btnRaporlar);
            this.pnlMenu.Controls.Add(this.btnCezalar);
            this.pnlMenu.Controls.Add(this.btnBakimlar);
            this.pnlMenu.Controls.Add(this.btnOdemeler);
            this.pnlMenu.Controls.Add(this.btnKiralamalar);
            this.pnlMenu.Controls.Add(this.btnMusteriler);
            this.pnlMenu.Controls.Add(this.btnAraclar);
            this.pnlMenu.Controls.Add(this.btnDashboard);
            this.pnlMenu.Controls.Add(this.pnlLogo);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(220, 681);
            this.pnlMenu.TabIndex = 0;
            // 
            // btnCikis
            // 
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCikis.ForeColor = System.Drawing.Color.LightCoral;
            this.btnCikis.Location = new System.Drawing.Point(0, 631);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(220, 50);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnRaporlar.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnRaporlar.Location = new System.Drawing.Point(0, 430);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(220, 50);
            this.btnRaporlar.TabIndex = 8;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRaporlar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnCezalar
            // 
            this.btnCezalar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCezalar.FlatAppearance.BorderSize = 0;
            this.btnCezalar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCezalar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCezalar.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnCezalar.Location = new System.Drawing.Point(0, 380);
            this.btnCezalar.Name = "btnCezalar";
            this.btnCezalar.Size = new System.Drawing.Size(220, 50);
            this.btnCezalar.TabIndex = 7;
            this.btnCezalar.Text = "Trafik Cezaları";
            this.btnCezalar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCezalar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCezalar.UseVisualStyleBackColor = true;
            this.btnCezalar.Click += new System.EventHandler(this.btnCezalar_Click);
            // 
            // btnBakimlar
            // 
            this.btnBakimlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBakimlar.FlatAppearance.BorderSize = 0;
            this.btnBakimlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBakimlar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnBakimlar.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnBakimlar.Location = new System.Drawing.Point(0, 330);
            this.btnBakimlar.Name = "btnBakimlar";
            this.btnBakimlar.Size = new System.Drawing.Size(220, 50);
            this.btnBakimlar.TabIndex = 6;
            this.btnBakimlar.Text = "Bakım Kayıtları";
            this.btnBakimlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBakimlar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBakimlar.UseVisualStyleBackColor = true;
            this.btnBakimlar.Click += new System.EventHandler(this.btnBakimlar_Click);
            // 
            // btnOdemeler
            // 
            this.btnOdemeler.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOdemeler.FlatAppearance.BorderSize = 0;
            this.btnOdemeler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnOdemeler.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnOdemeler.Location = new System.Drawing.Point(0, 280);
            this.btnOdemeler.Name = "btnOdemeler";
            this.btnOdemeler.Size = new System.Drawing.Size(220, 50);
            this.btnOdemeler.TabIndex = 5;
            this.btnOdemeler.Text = "Ödemeler";
            this.btnOdemeler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOdemeler.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnOdemeler.UseVisualStyleBackColor = true;
            this.btnOdemeler.Click += new System.EventHandler(this.btnOdemeler_Click);
            // 
            // btnKiralamalar
            // 
            this.btnKiralamalar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnKiralamalar.FlatAppearance.BorderSize = 0;
            this.btnKiralamalar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiralamalar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnKiralamalar.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnKiralamalar.Location = new System.Drawing.Point(0, 230);
            this.btnKiralamalar.Name = "btnKiralamalar";
            this.btnKiralamalar.Size = new System.Drawing.Size(220, 50);
            this.btnKiralamalar.TabIndex = 4;
            this.btnKiralamalar.Text = "Kiralama / Teslim";
            this.btnKiralamalar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKiralamalar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnKiralamalar.UseVisualStyleBackColor = true;
            this.btnKiralamalar.Click += new System.EventHandler(this.btnKiralamalar_Click);
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMusteriler.FlatAppearance.BorderSize = 0;
            this.btnMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnMusteriler.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnMusteriler.Location = new System.Drawing.Point(0, 180);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(220, 50);
            this.btnMusteriler.TabIndex = 3;
            this.btnMusteriler.Text = "Müşteriler";
            this.btnMusteriler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMusteriler.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMusteriler.UseVisualStyleBackColor = true;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            // 
            // btnAraclar
            // 
            this.btnAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAraclar.FlatAppearance.BorderSize = 0;
            this.btnAraclar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAraclar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAraclar.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnAraclar.Location = new System.Drawing.Point(0, 130);
            this.btnAraclar.Name = "btnAraclar";
            this.btnAraclar.Size = new System.Drawing.Size(220, 50);
            this.btnAraclar.TabIndex = 2;
            this.btnAraclar.Text = "Araçlar";
            this.btnAraclar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAraclar.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAraclar.UseVisualStyleBackColor = true;
            this.btnAraclar.Click += new System.EventHandler(this.btnAraclar_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDashboard.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnDashboard.Location = new System.Drawing.Point(0, 80);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(220, 50);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(43)))), ((int)(((byte)(55)))));
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(220, 80);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 25);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(155, 25);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Araç Filo Yönetim";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.lblKullaniciBilgi);
            this.pnlTopBar.Controls.Add(this.lblSayfaBasligi);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(220, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1044, 80);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblKullaniciBilgi
            // 
            this.lblKullaniciBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKullaniciBilgi.AutoSize = true;
            this.lblKullaniciBilgi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblKullaniciBilgi.Location = new System.Drawing.Point(820, 30);
            this.lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            this.lblKullaniciBilgi.Size = new System.Drawing.Size(200, 19);
            this.lblKullaniciBilgi.TabIndex = 1;
            this.lblKullaniciBilgi.Text = "Hoşgeldiniz, Kullanıcı (Rol)";
            this.lblKullaniciBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSayfaBasligi
            // 
            this.lblSayfaBasligi.AutoSize = true;
            this.lblSayfaBasligi.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSayfaBasligi.Location = new System.Drawing.Point(20, 20);
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Size = new System.Drawing.Size(126, 32);
            this.lblSayfaBasligi.TabIndex = 0;
            this.lblSayfaBasligi.Text = "Ana Sayfa";
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 80);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1044, 601);
            this.pnlContent.TabIndex = 2;
            this.pnlContent.BackColor = System.Drawing.Color.WhiteSmoke;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlMenu);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Araç Kiralama ve Filo Yönetim Sistemi";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnCezalar;
        private System.Windows.Forms.Button btnBakimlar;
        private System.Windows.Forms.Button btnOdemeler;
        private System.Windows.Forms.Button btnKiralamalar;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnAraclar;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblKullaniciBilgi;
        private System.Windows.Forms.Label lblSayfaBasligi;
        private System.Windows.Forms.Panel pnlContent;
    }
}
