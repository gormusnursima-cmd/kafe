namespace Kafe.UI
{
    partial class AnaKasaFormu
    {
        private System.ComponentModel.IContainer? components = null;

        private System.Windows.Forms.Panel pnlHeader = null!;
        private System.Windows.Forms.Panel pnlHeaderSol = null!;
        private System.Windows.Forms.Label lblMarka = null!;
        private System.Windows.Forms.Button btnNavMenu = null!;
        private System.Windows.Forms.Button btnNavFire = null!;
        private System.Windows.Forms.Button btnNavYonetici = null!;
        private System.Windows.Forms.Panel pnlHeaderSag = null!;
        private System.Windows.Forms.Label lblSiparisNo = null!;
        private System.Windows.Forms.Label lblCalisan = null!;
        private System.Windows.Forms.Label lblTarihSaat = null!;

        private System.Windows.Forms.Panel pnlKategoriBar = null!;
        private System.Windows.Forms.FlowLayoutPanel flpKategoriler = null!;
        private System.Windows.Forms.Button btnKatTumu = null!;
        private System.Windows.Forms.Button btnKatSicak = null!;
        private System.Windows.Forms.Button btnKatSoguk = null!;
        private System.Windows.Forms.Button btnKatCay = null!;
        private System.Windows.Forms.Button btnKatYiyecek = null!;
        private System.Windows.Forms.Button btnKatTatli = null!;
        private System.Windows.Forms.Panel pnlArama = null!;
        private System.Windows.Forms.Panel pnlAramaKutusu = null!;
        private System.Windows.Forms.Label lblAramaIkon = null!;
        private System.Windows.Forms.TextBox txtUrunAra = null!;

        private System.Windows.Forms.Panel pnlSepet = null!;
        private System.Windows.Forms.Label lblSepetBaslik = null!;
        private System.Windows.Forms.Panel pnlSepetListeKapsayici = null!;
        private System.Windows.Forms.FlowLayoutPanel flpSepetListesi = null!;
        private System.Windows.Forms.Panel pnlSepetAlt = null!;
        private System.Windows.Forms.Panel pnlOzetKart = null!;
        private System.Windows.Forms.Label lblAraToplamBaslik = null!;
        private System.Windows.Forms.Label lblAraToplamDeger = null!;
        private System.Windows.Forms.Label lblKdvBaslik = null!;
        private System.Windows.Forms.Label lblKdvDeger = null!;
        private System.Windows.Forms.Panel pnlGenelToplam = null!;
        private System.Windows.Forms.Label lblGenelToplamBaslik = null!;
        private System.Windows.Forms.Label lblGenelToplamDeger = null!;
        private System.Windows.Forms.Button btnNakitOdeme = null!;
        private System.Windows.Forms.Button btnKartOdeme = null!;
        private System.Windows.Forms.Button btnNfcOdeme = null!;
        private System.Windows.Forms.Button btnSepetiTemizle = null!;
        private System.Windows.Forms.Button btnBilgiFisi = null!;

        private System.Windows.Forms.FlowLayoutPanel flpUrunler = null!;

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
            pnlHeader = new Panel();
            pnlHeaderSol = new Panel();
            btnNavYonetici = new Button();
            btnNavFire = new Button();
            btnNavMenu = new Button();
            lblMarka = new Label();
            pnlHeaderSag = new Panel();
            lblTarihSaat = new Label();
            lblCalisan = new Label();
            lblSiparisNo = new Label();
            pnlKategoriBar = new Panel();
            flpKategoriler = new FlowLayoutPanel();
            btnKatTumu = new Button();
            btnKatSicak = new Button();
            btnKatSoguk = new Button();
            btnKatCay = new Button();
            btnKatYiyecek = new Button();
            btnKatTatli = new Button();
            pnlArama = new Panel();
            pnlAramaKutusu = new Panel();
            txtUrunAra = new TextBox();
            lblAramaIkon = new Label();
            pnlSepet = new Panel();
            pnlSepetListeKapsayici = new Panel();
            flpSepetListesi = new FlowLayoutPanel();
            pnlSepetAlt = new Panel();
            pnlOzetKart = new Panel();
            lblAraToplamBaslik = new Label();
            lblAraToplamDeger = new Label();
            lblKdvBaslik = new Label();
            lblKdvDeger = new Label();
            pnlGenelToplam = new Panel();
            lblGenelToplamDeger = new Label();
            lblGenelToplamBaslik = new Label();
            btnNakitOdeme = new Button();
            btnKartOdeme = new Button();
            btnNfcOdeme = new Button();
            btnSepetiTemizle = new Button();
            btnBilgiFisi = new Button();
            lblSepetBaslik = new Label();
            flpUrunler = new FlowLayoutPanel();
            pnlHeader.SuspendLayout();
            pnlHeaderSol.SuspendLayout();
            pnlHeaderSag.SuspendLayout();
            pnlKategoriBar.SuspendLayout();
            flpKategoriler.SuspendLayout();
            pnlArama.SuspendLayout();
            pnlAramaKutusu.SuspendLayout();
            pnlSepet.SuspendLayout();
            pnlSepetListeKapsayici.SuspendLayout();
            pnlSepetAlt.SuspendLayout();
            pnlOzetKart.SuspendLayout();
            pnlGenelToplam.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(22, 34, 49);
            pnlHeader.Controls.Add(pnlHeaderSol);
            pnlHeader.Controls.Add(pnlHeaderSag);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(18, 0, 18, 0);
            pnlHeader.Size = new Size(1440, 78);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderSol
            // 
            pnlHeaderSol.BackColor = Color.FromArgb(22, 34, 49);
            pnlHeaderSol.Controls.Add(btnNavYonetici);
            pnlHeaderSol.Controls.Add(btnNavFire);
            pnlHeaderSol.Controls.Add(btnNavMenu);
            pnlHeaderSol.Controls.Add(lblMarka);
            pnlHeaderSol.Dock = DockStyle.Fill;
            pnlHeaderSol.Location = new Point(18, 0);
            pnlHeaderSol.Margin = new Padding(3, 4, 3, 4);
            pnlHeaderSol.Name = "pnlHeaderSol";
            pnlHeaderSol.Size = new Size(855, 78);
            pnlHeaderSol.TabIndex = 0;
            // 
            // btnNavYonetici
            // 
            btnNavYonetici.BackColor = Color.FromArgb(42, 59, 81);
            btnNavYonetici.Cursor = Cursors.Hand;
            btnNavYonetici.FlatAppearance.BorderSize = 0;
            btnNavYonetici.FlatStyle = FlatStyle.Flat;
            btnNavYonetici.Font = new Font("Segoe UI", 9.5F);
            btnNavYonetici.ForeColor = Color.FromArgb(196, 208, 220);
            btnNavYonetici.Location = new Point(606, 14);
            btnNavYonetici.Margin = new Padding(3, 4, 3, 4);
            btnNavYonetici.Name = "btnNavYonetici";
            btnNavYonetici.Size = new Size(162, 48);
            btnNavYonetici.TabIndex = 3;
            btnNavYonetici.Text = "Yönetici Paneli";
            btnNavYonetici.UseVisualStyleBackColor = false;
            btnNavYonetici.Click += btnNavYonetici_Click;
            // 
            // btnNavFire
            // 
            btnNavFire.BackColor = Color.FromArgb(42, 59, 81);
            btnNavFire.Cursor = Cursors.Hand;
            btnNavFire.FlatAppearance.BorderSize = 0;
            btnNavFire.FlatStyle = FlatStyle.Flat;
            btnNavFire.Font = new Font("Segoe UI", 9.5F);
            btnNavFire.ForeColor = Color.FromArgb(196, 208, 220);
            btnNavFire.Location = new Point(443, 14);
            btnNavFire.Margin = new Padding(3, 4, 3, 4);
            btnNavFire.Name = "btnNavFire";
            btnNavFire.Size = new Size(151, 48);
            btnNavFire.TabIndex = 2;
            btnNavFire.Text = "▲  Fire Bildirimi";
            btnNavFire.UseVisualStyleBackColor = false;
            btnNavFire.Click += btnNavFire_Click;
            // 
            // btnNavMenu
            // 
            btnNavMenu.BackColor = Color.FromArgb(200, 131, 61);
            btnNavMenu.Cursor = Cursors.Hand;
            btnNavMenu.FlatAppearance.BorderSize = 0;
            btnNavMenu.FlatStyle = FlatStyle.Flat;
            btnNavMenu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavMenu.ForeColor = Color.White;
            btnNavMenu.Location = new Point(279, 14);
            btnNavMenu.Margin = new Padding(3, 4, 3, 4);
            btnNavMenu.Name = "btnNavMenu";
            btnNavMenu.Size = new Size(153, 48);
            btnNavMenu.TabIndex = 1;
            btnNavMenu.Text = "Menü & Kasa";
            btnNavMenu.UseVisualStyleBackColor = false;
            btnNavMenu.Click += btnNavMenu_Click;
            // 
            // lblMarka
            // 
            lblMarka.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblMarka.ForeColor = Color.White;
            lblMarka.Location = new Point(2, 16);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(261, 46);
            lblMarka.TabIndex = 0;
            lblMarka.Text = "☕  SOLİVA KAFE";
            lblMarka.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderSag
            // 
            pnlHeaderSag.BackColor = Color.FromArgb(22, 34, 49);
            pnlHeaderSag.Controls.Add(lblTarihSaat);
            pnlHeaderSag.Controls.Add(lblCalisan);
            pnlHeaderSag.Controls.Add(lblSiparisNo);
            pnlHeaderSag.Dock = DockStyle.Right;
            pnlHeaderSag.Location = new Point(873, 0);
            pnlHeaderSag.Margin = new Padding(3, 4, 3, 4);
            pnlHeaderSag.Name = "pnlHeaderSag";
            pnlHeaderSag.Size = new Size(549, 78);
            pnlHeaderSag.TabIndex = 1;
            // 
            // lblTarihSaat
            // 
            lblTarihSaat.Font = new Font("Segoe UI", 9F);
            lblTarihSaat.ForeColor = Color.FromArgb(196, 208, 220);
            lblTarihSaat.Location = new Point(359, 18);
            lblTarihSaat.Name = "lblTarihSaat";
            lblTarihSaat.Size = new Size(183, 40);
            lblTarihSaat.TabIndex = 2;
            lblTarihSaat.Text = "29.12.2026 — 19:11";
            lblTarihSaat.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCalisan
            // 
            lblCalisan.Font = new Font("Segoe UI", 9F);
            lblCalisan.ForeColor = Color.FromArgb(196, 208, 220);
            lblCalisan.Location = new Point(178, 18);
            lblCalisan.Name = "lblCalisan";
            lblCalisan.Size = new Size(171, 40);
            lblCalisan.TabIndex = 1;
            lblCalisan.Text = "Çalışan: Mehmet Ş.";
            lblCalisan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSiparisNo
            // 
            lblSiparisNo.BackColor = Color.FromArgb(35, 50, 69);
            lblSiparisNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSiparisNo.ForeColor = Color.White;
            lblSiparisNo.Location = new Point(23, 18);
            lblSiparisNo.Name = "lblSiparisNo";
            lblSiparisNo.Size = new Size(142, 40);
            lblSiparisNo.TabIndex = 0;
            lblSiparisNo.Text = "Sipariş: #1042";
            lblSiparisNo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlKategoriBar
            // 
            pnlKategoriBar.BackColor = Color.FromArgb(33, 47, 66);
            pnlKategoriBar.Controls.Add(flpKategoriler);
            pnlKategoriBar.Controls.Add(pnlArama);
            pnlKategoriBar.Dock = DockStyle.Top;
            pnlKategoriBar.Location = new Point(0, 78);
            pnlKategoriBar.Margin = new Padding(3, 4, 3, 4);
            pnlKategoriBar.Name = "pnlKategoriBar";
            pnlKategoriBar.Padding = new Padding(18, 10, 18, 10);
            pnlKategoriBar.Size = new Size(1440, 70);
            pnlKategoriBar.TabIndex = 1;
            // 
            // flpKategoriler
            // 
            flpKategoriler.BackColor = Color.FromArgb(33, 47, 66);
            flpKategoriler.Controls.Add(btnKatTumu);
            flpKategoriler.Controls.Add(btnKatSicak);
            flpKategoriler.Controls.Add(btnKatSoguk);
            flpKategoriler.Controls.Add(btnKatCay);
            flpKategoriler.Controls.Add(btnKatYiyecek);
            flpKategoriler.Controls.Add(btnKatTatli);
            flpKategoriler.Dock = DockStyle.Fill;
            flpKategoriler.Location = new Point(18, 10);
            flpKategoriler.Margin = new Padding(3, 4, 3, 4);
            flpKategoriler.Name = "flpKategoriler";
            flpKategoriler.Size = new Size(1107, 50);
            flpKategoriler.TabIndex = 0;
            flpKategoriler.WrapContents = false;
            // 
            // btnKatTumu
            // 
            btnKatTumu.BackColor = Color.FromArgb(200, 131, 61);
            btnKatTumu.Cursor = Cursors.Hand;
            btnKatTumu.FlatAppearance.BorderSize = 0;
            btnKatTumu.FlatStyle = FlatStyle.Flat;
            btnKatTumu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatTumu.ForeColor = Color.White;
            btnKatTumu.Location = new Point(0, 2);
            btnKatTumu.Margin = new Padding(0, 2, 9, 0);
            btnKatTumu.Name = "btnKatTumu";
            btnKatTumu.Size = new Size(133, 44);
            btnKatTumu.TabIndex = 0;
            btnKatTumu.Tag = "Tümü";
            btnKatTumu.Text = "Tüm Ürünler";
            btnKatTumu.UseVisualStyleBackColor = false;
            btnKatTumu.Click += KategoriButonu_Click;
            // 
            // btnKatSicak
            // 
            btnKatSicak.BackColor = Color.FromArgb(42, 59, 81);
            btnKatSicak.Cursor = Cursors.Hand;
            btnKatSicak.FlatAppearance.BorderSize = 0;
            btnKatSicak.FlatStyle = FlatStyle.Flat;
            btnKatSicak.Font = new Font("Segoe UI", 9F);
            btnKatSicak.ForeColor = Color.FromArgb(196, 208, 220);
            btnKatSicak.Location = new Point(142, 2);
            btnKatSicak.Margin = new Padding(0, 2, 9, 0);
            btnKatSicak.Name = "btnKatSicak";
            btnKatSicak.Size = new Size(151, 44);
            btnKatSicak.TabIndex = 1;
            btnKatSicak.Tag = "Sıcak İçecekler";
            btnKatSicak.Text = "Sıcak İçecekler";
            btnKatSicak.UseVisualStyleBackColor = false;
            btnKatSicak.Click += KategoriButonu_Click;
            // 
            // btnKatSoguk
            // 
            btnKatSoguk.BackColor = Color.FromArgb(42, 59, 81);
            btnKatSoguk.Cursor = Cursors.Hand;
            btnKatSoguk.FlatAppearance.BorderSize = 0;
            btnKatSoguk.FlatStyle = FlatStyle.Flat;
            btnKatSoguk.Font = new Font("Segoe UI", 9F);
            btnKatSoguk.ForeColor = Color.FromArgb(196, 208, 220);
            btnKatSoguk.Location = new Point(302, 2);
            btnKatSoguk.Margin = new Padding(0, 2, 9, 0);
            btnKatSoguk.Name = "btnKatSoguk";
            btnKatSoguk.Size = new Size(153, 44);
            btnKatSoguk.TabIndex = 2;
            btnKatSoguk.Tag = "Soğuk İçecekler";
            btnKatSoguk.Text = "Soğuk İçecekler";
            btnKatSoguk.UseVisualStyleBackColor = false;
            btnKatSoguk.Click += KategoriButonu_Click;
            // 
            // btnKatCay
            // 
            btnKatCay.BackColor = Color.FromArgb(42, 59, 81);
            btnKatCay.Cursor = Cursors.Hand;
            btnKatCay.FlatAppearance.BorderSize = 0;
            btnKatCay.FlatStyle = FlatStyle.Flat;
            btnKatCay.Font = new Font("Segoe UI", 9F);
            btnKatCay.ForeColor = Color.FromArgb(196, 208, 220);
            btnKatCay.Location = new Point(464, 2);
            btnKatCay.Margin = new Padding(0, 2, 9, 0);
            btnKatCay.Name = "btnKatCay";
            btnKatCay.Size = new Size(96, 44);
            btnKatCay.TabIndex = 3;
            btnKatCay.Tag = "Çaylar";
            btnKatCay.Text = "Çaylar";
            btnKatCay.UseVisualStyleBackColor = false;
            btnKatCay.Click += KategoriButonu_Click;
            // 
            // btnKatYiyecek
            // 
            btnKatYiyecek.BackColor = Color.FromArgb(42, 59, 81);
            btnKatYiyecek.Cursor = Cursors.Hand;
            btnKatYiyecek.FlatAppearance.BorderSize = 0;
            btnKatYiyecek.FlatStyle = FlatStyle.Flat;
            btnKatYiyecek.Font = new Font("Segoe UI", 9F);
            btnKatYiyecek.ForeColor = Color.FromArgb(196, 208, 220);
            btnKatYiyecek.Location = new Point(569, 2);
            btnKatYiyecek.Margin = new Padding(0, 2, 9, 0);
            btnKatYiyecek.Name = "btnKatYiyecek";
            btnKatYiyecek.Size = new Size(117, 44);
            btnKatYiyecek.TabIndex = 4;
            btnKatYiyecek.Tag = "Yiyecekler";
            btnKatYiyecek.Text = "Yiyecekler";
            btnKatYiyecek.UseVisualStyleBackColor = false;
            btnKatYiyecek.Click += KategoriButonu_Click;
            // 
            // btnKatTatli
            // 
            btnKatTatli.BackColor = Color.FromArgb(42, 59, 81);
            btnKatTatli.Cursor = Cursors.Hand;
            btnKatTatli.FlatAppearance.BorderSize = 0;
            btnKatTatli.FlatStyle = FlatStyle.Flat;
            btnKatTatli.Font = new Font("Segoe UI", 9F);
            btnKatTatli.ForeColor = Color.FromArgb(196, 208, 220);
            btnKatTatli.Location = new Point(695, 2);
            btnKatTatli.Margin = new Padding(0, 2, 0, 0);
            btnKatTatli.Name = "btnKatTatli";
            btnKatTatli.Size = new Size(101, 44);
            btnKatTatli.TabIndex = 5;
            btnKatTatli.Tag = "Tatlılar";
            btnKatTatli.Text = "Tatlılar";
            btnKatTatli.UseVisualStyleBackColor = false;
            btnKatTatli.Click += KategoriButonu_Click;
            // 
            // pnlArama
            // 
            pnlArama.BackColor = Color.FromArgb(33, 47, 66);
            pnlArama.Controls.Add(pnlAramaKutusu);
            pnlArama.Dock = DockStyle.Right;
            pnlArama.Location = new Point(1125, 10);
            pnlArama.Margin = new Padding(3, 4, 3, 4);
            pnlArama.Name = "pnlArama";
            pnlArama.Size = new Size(297, 50);
            pnlArama.TabIndex = 1;
            // 
            // pnlAramaKutusu
            // 
            pnlAramaKutusu.BackColor = Color.FromArgb(22, 34, 49);
            pnlAramaKutusu.Controls.Add(txtUrunAra);
            pnlAramaKutusu.Controls.Add(lblAramaIkon);
            pnlAramaKutusu.Dock = DockStyle.Fill;
            pnlAramaKutusu.Location = new Point(0, 0);
            pnlAramaKutusu.Margin = new Padding(3, 4, 3, 4);
            pnlAramaKutusu.Name = "pnlAramaKutusu";
            pnlAramaKutusu.Padding = new Padding(9, 10, 11, 8);
            pnlAramaKutusu.Size = new Size(297, 50);
            pnlAramaKutusu.TabIndex = 0;
            // 
            // txtUrunAra
            // 
            txtUrunAra.BackColor = Color.FromArgb(22, 34, 49);
            txtUrunAra.BorderStyle = BorderStyle.None;
            txtUrunAra.Dock = DockStyle.Fill;
            txtUrunAra.Font = new Font("Segoe UI", 9.5F);
            txtUrunAra.ForeColor = Color.White;
            txtUrunAra.Location = new Point(39, 10);
            txtUrunAra.Margin = new Padding(3, 4, 3, 4);
            txtUrunAra.Name = "txtUrunAra";
            txtUrunAra.PlaceholderText = "Ürün Ara...";
            txtUrunAra.Size = new Size(247, 22);
            txtUrunAra.TabIndex = 1;
            txtUrunAra.TextChanged += txtUrunAra_TextChanged;
            // 
            // lblAramaIkon
            // 
            lblAramaIkon.Dock = DockStyle.Left;
            lblAramaIkon.Font = new Font("Segoe UI", 9.5F);
            lblAramaIkon.ForeColor = Color.FromArgb(148, 163, 184);
            lblAramaIkon.Location = new Point(9, 10);
            lblAramaIkon.Name = "lblAramaIkon";
            lblAramaIkon.Size = new Size(30, 32);
            lblAramaIkon.TabIndex = 0;
            lblAramaIkon.Text = "🔍";
            lblAramaIkon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSepet
            // 
            pnlSepet.BackColor = Color.FromArgb(21, 34, 50);
            pnlSepet.Controls.Add(pnlSepetListeKapsayici);
            pnlSepet.Controls.Add(pnlSepetAlt);
            pnlSepet.Controls.Add(lblSepetBaslik);
            pnlSepet.Dock = DockStyle.Right;
            pnlSepet.Location = new Point(1029, 148);
            pnlSepet.Margin = new Padding(3, 4, 3, 4);
            pnlSepet.Name = "pnlSepet";
            pnlSepet.Padding = new Padding(16, 16, 16, 18);
            pnlSepet.Size = new Size(411, 692);
            pnlSepet.TabIndex = 2;
            // 
            // pnlSepetListeKapsayici
            // 
            pnlSepetListeKapsayici.BackColor = Color.White;
            pnlSepetListeKapsayici.Controls.Add(flpSepetListesi);
            pnlSepetListeKapsayici.Dock = DockStyle.Fill;
            pnlSepetListeKapsayici.Location = new Point(16, 62);
            pnlSepetListeKapsayici.Margin = new Padding(3, 4, 3, 4);
            pnlSepetListeKapsayici.Name = "pnlSepetListeKapsayici";
            pnlSepetListeKapsayici.Padding = new Padding(9, 10, 9, 10);
            pnlSepetListeKapsayici.Size = new Size(379, 230);
            pnlSepetListeKapsayici.TabIndex = 1;
            // 
            // flpSepetListesi
            // 
            flpSepetListesi.AutoScroll = true;
            flpSepetListesi.BackColor = Color.White;
            flpSepetListesi.Dock = DockStyle.Fill;
            flpSepetListesi.FlowDirection = FlowDirection.TopDown;
            flpSepetListesi.Location = new Point(9, 10);
            flpSepetListesi.Margin = new Padding(3, 4, 3, 4);
            flpSepetListesi.Name = "flpSepetListesi";
            flpSepetListesi.Size = new Size(361, 210);
            flpSepetListesi.TabIndex = 0;
            flpSepetListesi.WrapContents = false;
            // 
            // pnlSepetAlt
            // 
            pnlSepetAlt.BackColor = Color.FromArgb(21, 34, 50);
            pnlSepetAlt.Controls.Add(pnlOzetKart);
            pnlSepetAlt.Controls.Add(btnNakitOdeme);
            pnlSepetAlt.Controls.Add(btnKartOdeme);
            pnlSepetAlt.Controls.Add(btnNfcOdeme);
            pnlSepetAlt.Controls.Add(btnSepetiTemizle);
            pnlSepetAlt.Controls.Add(btnBilgiFisi);
            pnlSepetAlt.Dock = DockStyle.Bottom;
            pnlSepetAlt.Location = new Point(16, 292);
            pnlSepetAlt.Margin = new Padding(3, 4, 3, 4);
            pnlSepetAlt.Name = "pnlSepetAlt";
            pnlSepetAlt.Size = new Size(379, 382);
            pnlSepetAlt.TabIndex = 2;
            // 
            // pnlOzetKart
            // 
            pnlOzetKart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOzetKart.BackColor = Color.White;
            pnlOzetKart.Controls.Add(lblAraToplamBaslik);
            pnlOzetKart.Controls.Add(lblAraToplamDeger);
            pnlOzetKart.Controls.Add(lblKdvBaslik);
            pnlOzetKart.Controls.Add(lblKdvDeger);
            pnlOzetKart.Controls.Add(pnlGenelToplam);
            pnlOzetKart.Location = new Point(0, 10);
            pnlOzetKart.Margin = new Padding(3, 4, 3, 4);
            pnlOzetKart.Name = "pnlOzetKart";
            pnlOzetKart.Size = new Size(379, 136);
            pnlOzetKart.TabIndex = 0;
            // 
            // lblAraToplamBaslik
            // 
            lblAraToplamBaslik.Font = new Font("Segoe UI", 9.5F);
            lblAraToplamBaslik.ForeColor = Color.FromArgb(107, 122, 140);
            lblAraToplamBaslik.Location = new Point(14, 10);
            lblAraToplamBaslik.Name = "lblAraToplamBaslik";
            lblAraToplamBaslik.Size = new Size(160, 28);
            lblAraToplamBaslik.TabIndex = 0;
            lblAraToplamBaslik.Text = "Ara Toplam:";
            lblAraToplamBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAraToplamDeger
            // 
            lblAraToplamDeger.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAraToplamDeger.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAraToplamDeger.ForeColor = Color.FromArgb(27, 39, 53);
            lblAraToplamDeger.Location = new Point(206, 10);
            lblAraToplamDeger.Name = "lblAraToplamDeger";
            lblAraToplamDeger.Size = new Size(160, 28);
            lblAraToplamDeger.TabIndex = 1;
            lblAraToplamDeger.Text = "0,00 TL";
            lblAraToplamDeger.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKdvBaslik
            // 
            lblKdvBaslik.Font = new Font("Segoe UI", 9.5F);
            lblKdvBaslik.ForeColor = Color.FromArgb(107, 122, 140);
            lblKdvBaslik.Location = new Point(14, 42);
            lblKdvBaslik.Name = "lblKdvBaslik";
            lblKdvBaslik.Size = new Size(160, 28);
            lblKdvBaslik.TabIndex = 2;
            lblKdvBaslik.Text = "KDV (%10):";
            lblKdvBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKdvDeger
            // 
            lblKdvDeger.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKdvDeger.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKdvDeger.ForeColor = Color.FromArgb(27, 39, 53);
            lblKdvDeger.Location = new Point(206, 42);
            lblKdvDeger.Name = "lblKdvDeger";
            lblKdvDeger.Size = new Size(160, 28);
            lblKdvDeger.TabIndex = 3;
            lblKdvDeger.Text = "0,00 TL";
            lblKdvDeger.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlGenelToplam
            // 
            pnlGenelToplam.BackColor = Color.FromArgb(200, 131, 61);
            pnlGenelToplam.Controls.Add(lblGenelToplamDeger);
            pnlGenelToplam.Controls.Add(lblGenelToplamBaslik);
            pnlGenelToplam.Dock = DockStyle.Bottom;
            pnlGenelToplam.Location = new Point(0, 80);
            pnlGenelToplam.Margin = new Padding(3, 4, 3, 4);
            pnlGenelToplam.Name = "pnlGenelToplam";
            pnlGenelToplam.Padding = new Padding(14, 0, 14, 0);
            pnlGenelToplam.Size = new Size(379, 56);
            pnlGenelToplam.TabIndex = 4;
            // 
            // lblGenelToplamDeger
            // 
            lblGenelToplamDeger.Dock = DockStyle.Fill;
            lblGenelToplamDeger.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblGenelToplamDeger.ForeColor = Color.White;
            lblGenelToplamDeger.Location = new Point(174, 0);
            lblGenelToplamDeger.Name = "lblGenelToplamDeger";
            lblGenelToplamDeger.Size = new Size(191, 56);
            lblGenelToplamDeger.TabIndex = 1;
            lblGenelToplamDeger.Text = "0,00 TL";
            lblGenelToplamDeger.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGenelToplamBaslik
            // 
            lblGenelToplamBaslik.Dock = DockStyle.Left;
            lblGenelToplamBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGenelToplamBaslik.ForeColor = Color.White;
            lblGenelToplamBaslik.Location = new Point(14, 0);
            lblGenelToplamBaslik.Name = "lblGenelToplamBaslik";
            lblGenelToplamBaslik.Size = new Size(160, 56);
            lblGenelToplamBaslik.TabIndex = 0;
            lblGenelToplamBaslik.Text = "GENEL TOPLAM:";
            lblGenelToplamBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnNakitOdeme
            // 
            btnNakitOdeme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnNakitOdeme.BackColor = Color.FromArgb(200, 131, 61);
            btnNakitOdeme.Cursor = Cursors.Hand;
            btnNakitOdeme.FlatAppearance.BorderSize = 0;
            btnNakitOdeme.FlatStyle = FlatStyle.Flat;
            btnNakitOdeme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNakitOdeme.ForeColor = Color.White;
            btnNakitOdeme.Location = new Point(0, 160);
            btnNakitOdeme.Margin = new Padding(3, 4, 3, 4);
            btnNakitOdeme.Name = "btnNakitOdeme";
            btnNakitOdeme.Size = new Size(379, 52);
            btnNakitOdeme.TabIndex = 1;
            btnNakitOdeme.Text = "NAKİT ÖDEME (F5)";
            btnNakitOdeme.UseVisualStyleBackColor = false;
            btnNakitOdeme.Click += btnNakitOdeme_Click;
            // 
            // btnKartOdeme
            // 
            btnKartOdeme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnKartOdeme.BackColor = Color.FromArgb(40, 58, 80);
            btnKartOdeme.Cursor = Cursors.Hand;
            btnKartOdeme.FlatAppearance.BorderSize = 0;
            btnKartOdeme.FlatStyle = FlatStyle.Flat;
            btnKartOdeme.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKartOdeme.ForeColor = Color.White;
            btnKartOdeme.Location = new Point(0, 220);
            btnKartOdeme.Margin = new Padding(3, 4, 3, 4);
            btnKartOdeme.Name = "btnKartOdeme";
            btnKartOdeme.Size = new Size(379, 46);
            btnKartOdeme.TabIndex = 2;
            btnKartOdeme.Text = "KART / PIN (F6)";
            btnKartOdeme.UseVisualStyleBackColor = false;
            btnKartOdeme.Click += btnKartOdeme_Click;
            // 
            // btnNfcOdeme
            // 
            btnNfcOdeme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnNfcOdeme.BackColor = Color.FromArgb(40, 58, 80);
            btnNfcOdeme.Cursor = Cursors.Hand;
            btnNfcOdeme.FlatAppearance.BorderSize = 0;
            btnNfcOdeme.FlatStyle = FlatStyle.Flat;
            btnNfcOdeme.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNfcOdeme.ForeColor = Color.White;
            btnNfcOdeme.Location = new Point(0, 274);
            btnNfcOdeme.Margin = new Padding(3, 4, 3, 4);
            btnNfcOdeme.Name = "btnNfcOdeme";
            btnNfcOdeme.Size = new Size(379, 46);
            btnNfcOdeme.TabIndex = 3;
            btnNfcOdeme.Text = "TEMASSIZ NFC (F7)";
            btnNfcOdeme.UseVisualStyleBackColor = false;
            btnNfcOdeme.Click += btnNfcOdeme_Click;
            // 
            // btnSepetiTemizle
            // 
            btnSepetiTemizle.BackColor = Color.FromArgb(28, 42, 59);
            btnSepetiTemizle.Cursor = Cursors.Hand;
            btnSepetiTemizle.FlatAppearance.BorderColor = Color.FromArgb(224, 98, 98);
            btnSepetiTemizle.FlatStyle = FlatStyle.Flat;
            btnSepetiTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSepetiTemizle.ForeColor = Color.FromArgb(224, 98, 98);
            btnSepetiTemizle.Location = new Point(0, 330);
            btnSepetiTemizle.Margin = new Padding(3, 4, 3, 4);
            btnSepetiTemizle.Name = "btnSepetiTemizle";
            btnSepetiTemizle.Size = new Size(183, 46);
            btnSepetiTemizle.TabIndex = 4;
            btnSepetiTemizle.Text = "× Sepeti Temizle";
            btnSepetiTemizle.UseVisualStyleBackColor = false;
            btnSepetiTemizle.Click += btnSepetiTemizle_Click;
            // 
            // btnBilgiFisi
            // 
            btnBilgiFisi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBilgiFisi.BackColor = Color.FromArgb(28, 42, 59);
            btnBilgiFisi.Cursor = Cursors.Hand;
            btnBilgiFisi.FlatAppearance.BorderColor = Color.FromArgb(92, 112, 136);
            btnBilgiFisi.FlatStyle = FlatStyle.Flat;
            btnBilgiFisi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBilgiFisi.ForeColor = Color.FromArgb(220, 229, 238);
            btnBilgiFisi.Location = new Point(197, 330);
            btnBilgiFisi.Margin = new Padding(3, 4, 3, 4);
            btnBilgiFisi.Name = "btnBilgiFisi";
            btnBilgiFisi.Size = new Size(183, 46);
            btnBilgiFisi.TabIndex = 5;
            btnBilgiFisi.Text = "Bilgi Fişi Yazdır";
            btnBilgiFisi.UseVisualStyleBackColor = false;
            btnBilgiFisi.Click += btnBilgiFisi_Click;
            // 
            // lblSepetBaslik
            // 
            lblSepetBaslik.BackColor = Color.FromArgb(21, 34, 50);
            lblSepetBaslik.Dock = DockStyle.Top;
            lblSepetBaslik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSepetBaslik.ForeColor = Color.White;
            lblSepetBaslik.Location = new Point(16, 16);
            lblSepetBaslik.Name = "lblSepetBaslik";
            lblSepetBaslik.Size = new Size(379, 46);
            lblSepetBaslik.TabIndex = 0;
            lblSepetBaslik.Text = "AKTİF SEPET (Sipariş #1042)";
            lblSepetBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flpUrunler
            // 
            flpUrunler.AutoScroll = true;
            flpUrunler.BackColor = Color.FromArgb(238, 242, 246);
            flpUrunler.Dock = DockStyle.Fill;
            flpUrunler.Location = new Point(0, 148);
            flpUrunler.Margin = new Padding(3, 4, 3, 4);
            flpUrunler.Name = "flpUrunler";
            flpUrunler.Padding = new Padding(16, 18, 9, 10);
            flpUrunler.Size = new Size(1029, 692);
            flpUrunler.TabIndex = 3;
            flpUrunler.Paint += flpUrunler_Paint;
            // 
            // AnaKasaFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(238, 242, 246);
            ClientSize = new Size(1440, 840);
            Controls.Add(flpUrunler);
            Controls.Add(pnlSepet);
            Controls.Add(pnlKategoriBar);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1162, 780);
            Name = "AnaKasaFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kıyı Kafe POS v1.0 — Satış & Kasa Ekranı";
            WindowState = FormWindowState.Maximized;
            Load += AnaKasaFormu_Load;
            KeyDown += AnaKasaFormu_KeyDown;
            pnlHeader.ResumeLayout(false);
            pnlHeaderSol.ResumeLayout(false);
            pnlHeaderSag.ResumeLayout(false);
            pnlKategoriBar.ResumeLayout(false);
            flpKategoriler.ResumeLayout(false);
            pnlArama.ResumeLayout(false);
            pnlAramaKutusu.ResumeLayout(false);
            pnlAramaKutusu.PerformLayout();
            pnlSepet.ResumeLayout(false);
            pnlSepetListeKapsayici.ResumeLayout(false);
            pnlSepetAlt.ResumeLayout(false);
            pnlOzetKart.ResumeLayout(false);
            pnlGenelToplam.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}