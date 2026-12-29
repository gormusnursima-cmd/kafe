using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Kafe.UI
{
    public partial class YoneticiPaneliFormu : Form
    {
        private static readonly CultureInfo TrKultur = new("tr-TR");
        private static readonly Color BasariYesili = Color.FromArgb(34, 139, 84);
        private static readonly Color KritikKirmiziArkaPlan = Color.FromArgb(254, 232, 232);

        private readonly List<FireBildirimFormu.HammaddeSecenek> _hammaddeler;
        private readonly List<SatisKaydi> _satislar;
        private readonly List<FireBildirimFormu.FireSatiri> _fireler;

        private Button btnSekmeFinans = null!;
        private Button btnSekmeStok = null!;
        private Button btnSekmeGecmis = null!;

        private Panel pnlFinans = null!;
        private Panel pnlStok = null!;
        private Panel pnlGecmis = null!;

        private Label lblCiroDeger = null!;
        private Label lblMaliyetDeger = null!;
        private Label lblFireDeger = null!;
        private Label lblNetKarDeger = null!;
        private NumericUpDown numSabitGider = null!;

        private DataGridView dgvStok = null!;
        private NumericUpDown numStokEkle = null!;
        private Label lblStokMesaj = null!;

        private DataGridView dgvSatisGecmis = null!;
        private DataGridView dgvFireGecmis = null!;

        public YoneticiPaneliFormu() : this(null, null, null)
        {
        }

        public YoneticiPaneliFormu(
            List<FireBildirimFormu.HammaddeSecenek>? hammaddeler,
            List<SatisKaydi>? satislar,
            List<FireBildirimFormu.FireSatiri>? fireler)
        {
            InitializeComponent();
            _hammaddeler = hammaddeler ?? FireBildirimFormu.VarsayilanHammaddeleriOlustur();
            _satislar = satislar ?? new List<SatisKaydi>();
            _fireler = fireler ?? new List<FireBildirimFormu.FireSatiri>();
            StartPosition = FormStartPosition.CenterParent;
            Load += YoneticiPaneliFormu_Load;
        }

        private int S(int piksel)
        {
            return (int)Math.Round(piksel * (DeviceDpi / 96f));
        }

        private void YoneticiPaneliFormu_Load(object? sender, EventArgs e)
        {
            TasarimiOlustur();
            SekmeSec("Finans");
            FinansGuncelle();
            StokTablosunuDoldur();
            GecmisTablolariniDoldur();

            if (Owner != null)
            {
                CenterToParent();
            }
            else
            {
                CenterToScreen();
            }
        }

        private void TasarimiOlustur()
        {
            Controls.Clear();
            BackColor = Tema.ArkaPlan;
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Text = "Kıyı Kafe POS — Yönetici Paneli";
            ClientSize = new Size(S(980), S(620));

            Panel pnlUst = new()
            {
                BackColor = Tema.UstBar,
                Dock = DockStyle.Top,
                Height = S(68)
            };

            Label lblBaslik = new()
            {
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                Location = new Point(S(24), S(12)),
                Size = new Size(S(600), S(26)),
                Text = "Yönetici Paneli"
            };

            Label lblAltBaslik = new()
            {
                ForeColor = Tema.YaziAcikSoluk,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(S(24), S(38)),
                Size = new Size(S(600), S(20)),
                Text = "Finansal özet, stok yönetimi ve POS / fire kayıt geçmişi"
            };

            Button btnKapatUst = new()
            {
                BackColor = Tema.KoyuButon,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(836), S(16)),
                Size = new Size(S(120), S(36)),
                Text = "Kapat"
            };
            btnKapatUst.FlatAppearance.BorderSize = 0;
            btnKapatUst.MouseEnter += (_, _) => btnKapatUst.BackColor = Tema.KoyuButonHover;
            btnKapatUst.MouseLeave += (_, _) => btnKapatUst.BackColor = Tema.KoyuButon;
            Tema.KoseYuvarlat(btnKapatUst, S(7));

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(btnKapatUst);

            // Sekme çubuğu
            Panel pnlSekmeler = new()
            {
                BackColor = Tema.KategoriBar,
                Dock = DockStyle.Top,
                Height = S(50),
                Padding = new Padding(S(24), S(8), S(24), S(8))
            };

            btnSekmeFinans = SekmeButonuOlustur("Finans & Kâr / Zarar", S(24), S(210));
            btnSekmeStok = SekmeButonuOlustur("Stok Yönetimi", S(244), S(180));
            btnSekmeGecmis = SekmeButonuOlustur("POS & Fire Geçmişi", S(434), S(200));

            btnSekmeFinans.Click += (_, _) => SekmeSec("Finans");
            btnSekmeStok.Click += (_, _) => SekmeSec("Stok");
            btnSekmeGecmis.Click += (_, _) => SekmeSec("Gecmis");

            pnlSekmeler.Controls.Add(btnSekmeFinans);
            pnlSekmeler.Controls.Add(btnSekmeStok);
            pnlSekmeler.Controls.Add(btnSekmeGecmis);

            // İçerik alanı
            Panel pnlIcerik = new()
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(S(24), S(16), S(24), S(16))
            };

            pnlFinans = FinansPaneliOlustur();
            pnlStok = StokPaneliOlustur();
            pnlGecmis = GecmisPaneliOlustur();

            pnlIcerik.Controls.Add(pnlFinans);
            pnlIcerik.Controls.Add(pnlStok);
            pnlIcerik.Controls.Add(pnlGecmis);

            Controls.Add(pnlIcerik);
            Controls.Add(pnlSekmeler);
            Controls.Add(pnlUst);

            CancelButton = btnKapatUst;
        }

        private Button SekmeButonuOlustur(string yazi, int sol, int genislik)
        {
            Button btn = new()
            {
                BackColor = Tema.KoyuSekme,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcikSoluk,
                Location = new Point(sol, S(8)),
                Size = new Size(genislik, S(34)),
                Text = yazi,
                UseMnemonic = false
            };
            btn.FlatAppearance.BorderSize = 0;
            Tema.KoseYuvarlat(btn, S(7));
            return btn;
        }

        private Panel FinansPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill
            };

            int kartW = S(220);
            int kartH = S(106);
            int bosluk = S(17);

            lblCiroDeger = OzetKartiOlustur(panel, "Toplam Ciro", 0, S(4), kartW, kartH, Tema.Karamel);
            lblMaliyetDeger = OzetKartiOlustur(panel, "Ürün Maliyeti (~%40)", kartW + bosluk, S(4), kartW, kartH, Tema.YaziKoyu);
            lblFireDeger = OzetKartiOlustur(panel, "Toplam Fire Maliyeti", (kartW + bosluk) * 2, S(4), kartW, kartH, Tema.KirmiziUyari);
            lblNetKarDeger = OzetKartiOlustur(panel, "Net Kâr / Zarar", (kartW + bosluk) * 3, S(4), kartW, kartH, BasariYesili);

            Panel pnlGider = new()
            {
                BackColor = Tema.ArkaPlan,
                Location = new Point(0, S(132)),
                Size = new Size(S(931), S(106))
            };
            pnlGider.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, pnlGider.ClientRectangle, Tema.KartArkaPlan, Tema.KartKenarlik, S(10));
            };

            Label lblGiderBaslik = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(S(22), S(16)),
                Size = new Size(S(320), S(24)),
                Text = "Sabit Gider (Kira, Elektrik, Personel vb.)"
            };

            numSabitGider = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Increment = 100m,
                Location = new Point(S(22), S(46)),
                Maximum = 1000000m,
                Minimum = 0m,
                Size = new Size(S(220), S(32)),
                TextAlign = HorizontalAlignment.Right,
                Value = 0m
            };
            numSabitGider.ValueChanged += (_, _) => FinansGuncelle();

            Button btnRaporKaydet = new()
            {
                BackColor = Tema.Karamel,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(640), S(34)),
                Size = new Size(S(268), S(44)),
                Text = ".TXT FİNANS RAPORU KAYDET"
            };
            btnRaporKaydet.FlatAppearance.BorderSize = 0;
            btnRaporKaydet.MouseEnter += (_, _) => btnRaporKaydet.BackColor = Tema.KaramelHover;
            btnRaporKaydet.MouseLeave += (_, _) => btnRaporKaydet.BackColor = Tema.Karamel;
            btnRaporKaydet.Click += BtnRaporKaydet_Click;
            Tema.KoseYuvarlat(btnRaporKaydet, S(7));

            pnlGider.Controls.Add(lblGiderBaslik);
            pnlGider.Controls.Add(numSabitGider);
            pnlGider.Controls.Add(btnRaporKaydet);

            Label lblBilgi = new()
            {
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(S(4), S(254)),
                Size = new Size(S(920), S(44)),
                Text = "Not: Bu özet, mevcut oturumdaki satış ve fire kayıtlarından hesaplanır. Kafe.BLL bağlandığında tüm veriler veritabanından çekilecektir."
            };

            panel.Controls.Add(pnlGider);
            panel.Controls.Add(lblBilgi);
            return panel;
        }

        private Label OzetKartiOlustur(Panel ustPanel, string baslik, int sol, int ust, int genislik, int yukseklik, Color degerRengi)
        {
            Panel kart = new()
            {
                BackColor = Tema.ArkaPlan,
                Location = new Point(sol, ust),
                Size = new Size(genislik, yukseklik)
            };
            kart.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, kart.ClientRectangle, Tema.KartArkaPlan, Tema.KartKenarlik, S(10));
            };

            Label lblBaslik = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(S(16), S(16)),
                Size = new Size(genislik - S(32), S(22)),
                Text = baslik
            };

            Label lblDeger = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = degerRengi,
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                Location = new Point(S(16), S(44)),
                Size = new Size(genislik - S(32), S(40)),
                Text = "0,00 TL",
                TextAlign = ContentAlignment.MiddleLeft
            };

            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(lblDeger);
            ustPanel.Controls.Add(kart);
            return lblDeger;
        }

        private Panel StokPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill
            };

            dgvStok = TabloOlustur();
            dgvStok.Location = new Point(0, S(4));
            dgvStok.Size = new Size(S(931), S(380));
            dgvStok.Columns.Add("Ad", "Hammadde / Ürün");
            dgvStok.Columns.Add("Stok", "Mevcut Stok");
            dgvStok.Columns.Add("Kritik", "Kritik Sınır");
            dgvStok.Columns.Add("Birim", "Birim");
            dgvStok.Columns.Add("Durum", "Durum");
            dgvStok.Columns["Ad"]!.Width = S(280);

            Panel pnlAlt = new()
            {
                BackColor = Tema.ArkaPlan,
                Location = new Point(0, S(396)),
                Size = new Size(S(931), S(68))
            };
            pnlAlt.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, pnlAlt.ClientRectangle, Tema.KartArkaPlan, Tema.KartKenarlik, S(8));
            };

            Label lblEkle = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(18), S(20)),
                Size = new Size(S(145), S(28)),
                Text = "Eklenecek Miktar:",
                TextAlign = ContentAlignment.MiddleLeft
            };

            numStokEkle = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 10.5F),
                Increment = 5m,
                Location = new Point(S(168), S(20)),
                Maximum = 10000m,
                Minimum = 1m,
                Size = new Size(S(120), S(28)),
                Value = 10m
            };

            Button btnStokEkle = new()
            {
                BackColor = Tema.Karamel,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(302), S(16)),
                Size = new Size(S(165), S(36)),
                Text = "+ STOK EKLE"
            };
            btnStokEkle.FlatAppearance.BorderSize = 0;
            btnStokEkle.MouseEnter += (_, _) => btnStokEkle.BackColor = Tema.KaramelHover;
            btnStokEkle.MouseLeave += (_, _) => btnStokEkle.BackColor = Tema.Karamel;
            btnStokEkle.Click += BtnStokEkle_Click;
            Tema.KoseYuvarlat(btnStokEkle, S(7));

            lblStokMesaj = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(S(484), S(16)),
                Size = new Size(S(430), S(36)),
                Text = "Kritik stok seviyesindeki ürünler kırmızı gösterilir.",
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlAlt.Controls.Add(lblEkle);
            pnlAlt.Controls.Add(numStokEkle);
            pnlAlt.Controls.Add(btnStokEkle);
            pnlAlt.Controls.Add(lblStokMesaj);

            panel.Controls.Add(dgvStok);
            panel.Controls.Add(pnlAlt);
            return panel;
        }

        private Panel GecmisPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill
            };

            Label lblSatis = new()
            {
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(0, S(2)),
                Size = new Size(S(400), S(24)),
                Text = "POS Satış İşlem Geçmişi"
            };

            Button btnFisGor = new()
            {
                BackColor = Tema.KoyuButon,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(781), 0),
                Size = new Size(S(150), S(28)),
                Text = "Seçili Fişi Gör"
            };
            btnFisGor.FlatAppearance.BorderSize = 0;
            btnFisGor.Click += BtnFisGor_Click;
            Tema.KoseYuvarlat(btnFisGor, S(6));

            dgvSatisGecmis = TabloOlustur();
            dgvSatisGecmis.Location = new Point(0, S(32));
            dgvSatisGecmis.Size = new Size(S(931), S(196));
            dgvSatisGecmis.Columns.Add("SiparisNo", "Sipariş");
            dgvSatisGecmis.Columns.Add("Tarih", "Tarih / Saat");
            dgvSatisGecmis.Columns.Add("Yontem", "Ödeme Yöntemi");
            dgvSatisGecmis.Columns.Add("OnayKodu", "Onay Kodu");
            dgvSatisGecmis.Columns.Add("Tutar", "Tutar");

            Label lblFire = new()
            {
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(0, S(240)),
                Size = new Size(S(400), S(24)),
                Text = "Fire Kayıt Geçmişi"
            };

            dgvFireGecmis = TabloOlustur();
            dgvFireGecmis.Location = new Point(0, S(268));
            dgvFireGecmis.Size = new Size(S(931), S(196));
            dgvFireGecmis.Columns.Add("Tarih", "Tarih / Saat");
            dgvFireGecmis.Columns.Add("Urun", "Hammadde / Ürün");
            dgvFireGecmis.Columns.Add("Miktar", "Miktar");
            dgvFireGecmis.Columns.Add("Maliyet", "Maliyet");
            dgvFireGecmis.Columns.Add("Aciklama", "Açıklama");

            panel.Controls.Add(lblSatis);
            panel.Controls.Add(btnFisGor);
            panel.Controls.Add(dgvSatisGecmis);
            panel.Controls.Add(lblFire);
            panel.Controls.Add(dgvFireGecmis);
            return panel;
        }

        private static DataGridView TabloOlustur()
        {
            return new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
        }

        private void SekmeSec(string sekme)
        {
            bool finans = sekme == "Finans";
            bool stok = sekme == "Stok";
            bool gecmis = sekme == "Gecmis";

            pnlFinans.Visible = finans;
            pnlStok.Visible = stok;
            pnlGecmis.Visible = gecmis;

            SekmeStiliUygula(btnSekmeFinans, finans);
            SekmeStiliUygula(btnSekmeStok, stok);
            SekmeStiliUygula(btnSekmeGecmis, gecmis);

            if (finans) FinansGuncelle();
            if (stok) StokTablosunuDoldur();
            if (gecmis) GecmisTablolariniDoldur();
        }

        private static void SekmeStiliUygula(Button btn, bool aktif)
        {
            btn.BackColor = aktif ? Tema.Karamel : Tema.KoyuSekme;
            btn.ForeColor = aktif ? Tema.YaziAcik : Tema.YaziAcikSoluk;
        }

        private void FinansGuncelle()
        {
            decimal ciro = _satislar.Sum(s => s.Tutar);
            decimal urunMaliyeti = Math.Round(ciro * 0.40m, 2);
            decimal fireMaliyeti = _fireler.Sum(f => f.Maliyet);
            decimal sabitGider = numSabitGider.Value;
            decimal netKar = ciro - urunMaliyeti - fireMaliyeti - sabitGider;

            lblCiroDeger.Text = ParaFormatla(ciro);
            lblMaliyetDeger.Text = ParaFormatla(urunMaliyeti);
            lblFireDeger.Text = ParaFormatla(fireMaliyeti);
            lblNetKarDeger.Text = ParaFormatla(netKar);
            lblNetKarDeger.ForeColor = netKar >= 0 ? BasariYesili : Tema.KirmiziUyari;
        }

        private void StokTablosunuDoldur()
        {
            dgvStok.Rows.Clear();
            foreach (FireBildirimFormu.HammaddeSecenek h in _hammaddeler)
            {
                bool kritik = h.Stok <= h.KritikStok;
                int satirNo = dgvStok.Rows.Add(
                    h.Ad,
                    h.Stok.ToString("N2", TrKultur),
                    h.KritikStok.ToString("N2", TrKultur),
                    h.Birim,
                    kritik ? "KRİTİK" : "Yeterli");

                if (kritik)
                {
                    dgvStok.Rows[satirNo].DefaultCellStyle.BackColor = KritikKirmiziArkaPlan;
                    dgvStok.Rows[satirNo].DefaultCellStyle.ForeColor = Tema.KirmiziUyari;
                }
            }
        }

        private void BtnStokEkle_Click(object? sender, EventArgs e)
        {
            if (dgvStok.CurrentRow == null)
            {
                lblStokMesaj.ForeColor = Tema.KirmiziUyari;
                lblStokMesaj.Text = "Lütfen önce tablodan bir satır seçin.";
                return;
            }

            int indeks = dgvStok.CurrentRow.Index;
            if (indeks < 0 || indeks >= _hammaddeler.Count)
            {
                return;
            }

            FireBildirimFormu.HammaddeSecenek secili = _hammaddeler[indeks];
            secili.Stok += numStokEkle.Value;
            StokTablosunuDoldur();
            if (indeks < dgvStok.Rows.Count)
            {
                dgvStok.Rows[indeks].Selected = true;
            }

            lblStokMesaj.ForeColor = BasariYesili;
            lblStokMesaj.Text = $"{secili.Ad} stoğuna {numStokEkle.Value:N2} {secili.Birim} eklendi.";
        }

        private void GecmisTablolariniDoldur()
        {
            dgvSatisGecmis.Rows.Clear();
            foreach (SatisKaydi s in _satislar)
            {
                dgvSatisGecmis.Rows.Add(
                    $"#{s.SiparisNo}",
                    s.Tarih.ToString("dd.MM.yyyy HH:mm", TrKultur),
                    s.OdemeYontemi,
                    s.OnayKodu,
                    ParaFormatla(s.Tutar));
            }

            dgvFireGecmis.Rows.Clear();
            foreach (FireBildirimFormu.FireSatiri f in _fireler)
            {
                dgvFireGecmis.Rows.Add(
                    f.Tarih.ToString("dd.MM.yyyy HH:mm", TrKultur),
                    f.HammaddeAdi,
                    $"{f.Miktar:N2} {f.Birim}",
                    ParaFormatla(f.Maliyet),
                    f.Aciklama);
            }
        }

        private void BtnFisGor_Click(object? sender, EventArgs e)
        {
            if (dgvSatisGecmis.CurrentRow == null || dgvSatisGecmis.CurrentRow.Index >= _satislar.Count)
            {
                MessageBox.Show("Görüntülemek için önce bir satış kaydı seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SatisKaydi secili = _satislar[dgvSatisGecmis.CurrentRow.Index];
            MessageBox.Show(secili.FisMetni, $"Fiş — Sipariş #{secili.SiparisNo}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRaporKaydet_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog sfd = new()
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"KiyiKafe_Rapor_{DateTime.Now:yyyyMMdd_HHmm}.txt",
                Title = "Finans Raporunu Kaydet"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                StringBuilder rapor = new();
                rapor.AppendLine("====== KIYI KAFE POS — FİNANS RAPORU ======");
                rapor.AppendLine($"Tarih: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", TrKultur)}");
                rapor.AppendLine($"Toplam Satış Adedi: {_satislar.Count}");
                rapor.AppendLine($"Toplam Fire Kaydı:  {_fireler.Count}");
                rapor.AppendLine("-------------------------------------------");
                rapor.AppendLine($"Toplam Ciro:          {lblCiroDeger.Text}");
                rapor.AppendLine($"Tahmini Ürün Maliyeti:{lblMaliyetDeger.Text}");
                rapor.AppendLine($"Toplam Fire Maliyeti: {lblFireDeger.Text}");
                rapor.AppendLine($"Sabit Gider:          {ParaFormatla(numSabitGider.Value)}");
                rapor.AppendLine($"NET KÂR / ZARAR:      {lblNetKarDeger.Text}");
                rapor.AppendLine("===========================================");

                File.WriteAllText(sfd.FileName, rapor.ToString(), Encoding.UTF8);
                MessageBox.Show("Finans raporu başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ParaFormatla(decimal tutar)
        {
            return $"{tutar.ToString("N2", TrKultur)} TL";
        }

        public sealed class SatisKaydi
        {
            public int SiparisNo { get; set; }
            public DateTime Tarih { get; set; }
            public string OdemeYontemi { get; set; } = string.Empty;
            public string OnayKodu { get; set; } = string.Empty;
            public decimal Tutar { get; set; }
            public string FisMetni { get; set; } = string.Empty;
        }
    }
}