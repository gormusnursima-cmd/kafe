using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Kafe.BLL;
using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.IO;

namespace Kafe.UI
{
    public partial class YoneticiPaneliFormu : Form
    {
        private const decimal KdvOrani = 0.10m;

        private readonly List<hammadde> _hammaddeler;
        private readonly List<urun> _urunler;
        private readonly List<siparis> _siparisler;
        private readonly List<fireKaydi> _fireler;
        private readonly Dictionary<int, string> _fisMetinleri;

        private readonly stokManager _stokManager;
        private readonly fireManager _fireManager;
        private readonly UrunManager _urunManager;
        private readonly RaporManager _raporManager;

        private Button btnSekmeFinans = null!;
        private Button btnSekmeStok = null!;
        private Button btnSekmeUrunler = null!;
        private Button btnSekmeGecmis = null!;

        private Panel pnlFinans = null!;
        private Panel pnlStok = null!;
        private Panel pnlUrunler = null!;
        private Panel pnlGecmis = null!;

        private Label lblCiroDeger = null!;
        private Label lblMaliyetDeger = null!;
        private Label lblFireDeger = null!;
        private Label lblNetKarDeger = null!;
        private Label lblFinansBilgi = null!;
        private NumericUpDown numSabitGider = null!;
        private DataGridView dgvEnCokSatilan = null!;

        private DataGridView dgvStok = null!;
        private NumericUpDown numStokEkle = null!;
        private Label lblStokMesaj = null!;

        private DataGridView dgvUrunAnaliz = null!;

        private DataGridView dgvSatisGecmis = null!;
        private DataGridView dgvFireGecmis = null!;

        public YoneticiPaneliFormu()
            : this(
                new List<hammadde>(),
                new List<urun>(),
                new List<siparis>(),
                new List<fireKaydi>(),
                new Dictionary<int, string>(),
                null, null, null, null)
        {
        }

        public YoneticiPaneliFormu(
            List<hammadde> hammaddeler,
            List<urun> urunler,
            List<siparis> siparisler,
            List<fireKaydi> fireler,
            Dictionary<int, string> fisMetinleri,
            stokManager? stokManager,
            fireManager? fireManager,
            UrunManager? urunManager,
            RaporManager? raporManager)
        {
            InitializeComponent();
            _hammaddeler = hammaddeler ?? new List<hammadde>();
            _urunler = urunler ?? new List<urun>();
            _siparisler = siparisler ?? new List<siparis>();
            _fireler = fireler ?? new List<fireKaydi>();
            _fisMetinleri = fisMetinleri ?? new Dictionary<int, string>();

            _stokManager = stokManager ?? new stokManager();
            _fireManager = fireManager ?? new fireManager(_stokManager);
            _urunManager = urunManager ?? new UrunManager(_stokManager);
            _raporManager = raporManager ?? new RaporManager();

            StartPosition = FormStartPosition.CenterParent;
            Load += YoneticiPaneliFormu_Load;
        }

        private int S(int piksel)
        {
            return (int)(piksel * (DeviceDpi / 96f) + 0.5f);
        }

        private double KritikSinirGetir(hammadde h)
        {
            string birim = h.Birim != null ? h.Birim.ToLower() : "";
            if (birim == "adet") return 5;
            if (birim == "lt" || birim == "kg") return 5;
            return 500;
        }

        private string UrunEtiketi(urun u)
        {
            if (u is icecek)
            {
                icecek ic = (icecek)u;
                if (!string.IsNullOrWhiteSpace(ic.Boyut))
                {
                    return $"{u.Ad} ({ic.Boyut})";
                }
            }
            return u.Ad;
        }

        private void YoneticiPaneliFormu_Load(object? sender, EventArgs e)
        {
            TasarimiOlustur();
            SekmeSec("Finans");
            FinansGuncelle();
            StokTablosunuDoldur();
            UrunAnalizTablosunuDoldur();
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
            Text = "Soliva Kafe POS — Yönetici Paneli";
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
                Text = "Finansal özet, en çok satılanlar, stok yönetimi, ürün maliyet/kâr ve işlem geçmişi"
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

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(btnKapatUst);

            Panel pnlSekmeler = new()
            {
                BackColor = Tema.KategoriBar,
                Dock = DockStyle.Top,
                Height = S(50),
                Padding = new Padding(S(24), S(8), S(24), S(8))
            };

            btnSekmeFinans = SekmeButonuOlustur("Finans & Kâr / Zarar", S(24), S(205));
            btnSekmeStok = SekmeButonuOlustur("Stok Yönetimi", S(239), S(165));
            btnSekmeUrunler = SekmeButonuOlustur("Ürün Maliyet & Kâr", S(414), S(195));
            btnSekmeGecmis = SekmeButonuOlustur("POS & Fire Geçmişi", S(619), S(195));

            btnSekmeFinans.Click += (_, _) => SekmeSec("Finans");
            btnSekmeStok.Click += (_, _) => SekmeSec("Stok");
            btnSekmeUrunler.Click += (_, _) => SekmeSec("Urunler");
            btnSekmeGecmis.Click += (_, _) => SekmeSec("Gecmis");

            pnlSekmeler.Controls.Add(btnSekmeFinans);
            pnlSekmeler.Controls.Add(btnSekmeStok);
            pnlSekmeler.Controls.Add(btnSekmeUrunler);
            pnlSekmeler.Controls.Add(btnSekmeGecmis);

            Panel pnlIcerik = new()
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(S(24), S(16), S(24), S(16))
            };

            pnlFinans = FinansPaneliOlustur();
            pnlStok = StokPaneliOlustur();
            pnlUrunler = UrunlerPaneliOlustur();
            pnlGecmis = GecmisPaneliOlustur();

            pnlIcerik.Controls.Add(pnlFinans);
            pnlIcerik.Controls.Add(pnlStok);
            pnlIcerik.Controls.Add(pnlUrunler);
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
            int kartH = S(98);
            int bosluk = S(17);

            lblCiroDeger = OzetKartiOlustur(panel, "Toplam Ciro (KDV Dahil)", 0, S(4), kartW, kartH, Tema.Karamel);
            lblMaliyetDeger = OzetKartiOlustur(panel, "Gerçek Ürün Maliyeti", kartW + bosluk, S(4), kartW, kartH, Tema.YaziKoyu);
            lblFireDeger = OzetKartiOlustur(panel, "Toplam Fire Maliyeti", (kartW + bosluk) * 2, S(4), kartW, kartH, Tema.KirmiziUyari);
            lblNetKarDeger = OzetKartiOlustur(panel, "Net Kâr / Zarar", (kartW + bosluk) * 3, S(4), kartW, kartH, Tema.BasariYesili);

            Panel pnlGider = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(0, S(114)),
                Size = new Size(S(931), S(90))
            };

            Label lblGiderBaslik = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(20), S(12)),
                Size = new Size(S(360), S(22)),
                Text = "Sabit Gider (Kira, Elektrik, Personel vb.)"
            };

            numSabitGider = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Increment = 100m,
                Location = new Point(S(20), S(40)),
                Maximum = 1000000m,
                Minimum = 0m,
                Size = new Size(S(220), S(32)),
                TextAlign = HorizontalAlignment.Right,
                Value = 0m
            };
            numSabitGider.ValueChanged += (_, _) => FinansGuncelle();

            lblFinansBilgi = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(258), S(40)),
                Size = new Size(S(368), S(34)),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnRaporKaydet = new()
            {
                BackColor = Tema.Karamel,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(640), S(24)),
                Size = new Size(S(268), S(44)),
                Text = ".TXT FİNANS RAPORU KAYDET"
            };
            btnRaporKaydet.FlatAppearance.BorderSize = 0;
            btnRaporKaydet.MouseEnter += (_, _) => btnRaporKaydet.BackColor = Tema.KaramelHover;
            btnRaporKaydet.MouseLeave += (_, _) => btnRaporKaydet.BackColor = Tema.Karamel;
            btnRaporKaydet.Click += BtnRaporKaydet_Click;

            pnlGider.Controls.Add(lblGiderBaslik);
            pnlGider.Controls.Add(numSabitGider);
            pnlGider.Controls.Add(lblFinansBilgi);
            pnlGider.Controls.Add(btnRaporKaydet);

            Label lblEnCok = new()
            {
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(0, S(218)),
                Size = new Size(S(400), S(24)),
                Text = "En Çok Satılan Ürünler"
            };

            dgvEnCokSatilan = TabloOlustur();
            dgvEnCokSatilan.Location = new Point(0, S(246));
            dgvEnCokSatilan.Size = new Size(S(931), S(216));
            dgvEnCokSatilan.Columns.Add("UrunAdi", "Ürün");
            dgvEnCokSatilan.Columns.Add("ToplamAdet", "Satılan Adet");
            dgvEnCokSatilan.Columns.Add("ToplamSatis", "Toplam Satış (KDV Dahil)");
            dgvEnCokSatilan.Columns.Add("ToplamKar", "Toplam Kâr");

            panel.Controls.Add(pnlGider);
            panel.Controls.Add(lblEnCok);
            panel.Controls.Add(dgvEnCokSatilan);
            return panel;
        }

        private Label OzetKartiOlustur(Panel ustPanel, string baslik, int sol, int ust, int genislik, int yukseklik, Color degerRengi)
        {
            Panel kart = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(sol, ust),
                Size = new Size(genislik, yukseklik)
            };

            Label lblBaslik = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(S(14), S(14)),
                Size = new Size(genislik - S(28), S(22)),
                Text = baslik
            };

            Label lblDeger = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = degerRengi,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(S(14), S(40)),
                Size = new Size(genislik - S(28), S(40)),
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
            dgvStok.Columns.Add("BirimMaliyet", "Birim Maliyet");
            dgvStok.Columns.Add("StokDegeri", "Stok Değeri");
            dgvStok.Columns.Add("Durum", "Durum");
            dgvStok.Columns["Ad"]!.Width = S(220);

            Panel pnlAlt = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(0, S(396)),
                Size = new Size(S(931), S(68))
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
                Maximum = 100000m,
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

        private Panel UrunlerPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill
            };

            Label lblBaslik = new()
            {
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(0, S(4)),
                Size = new Size(S(700), S(24)),
                Text = "Ürün Bazlı Satış Fiyatı, Reçete Maliyeti ve Birim Kâr (KDV Hariç Hesap)"
            };

            dgvUrunAnaliz = TabloOlustur();
            dgvUrunAnaliz.Location = new Point(0, S(34));
            dgvUrunAnaliz.Size = new Size(S(931), S(428));
            dgvUrunAnaliz.Columns.Add("Urun", "Ürün");
            dgvUrunAnaliz.Columns.Add("Satis", "Satış Fiyatı (KDV Dahil)");
            dgvUrunAnaliz.Columns.Add("Maliyet", "Reçete Maliyeti");
            dgvUrunAnaliz.Columns.Add("Kar", "Birim Net Kâr");

            panel.Controls.Add(lblBaslik);
            panel.Controls.Add(dgvUrunAnaliz);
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

            dgvSatisGecmis = TabloOlustur();
            dgvSatisGecmis.Location = new Point(0, S(32));
            dgvSatisGecmis.Size = new Size(S(931), S(196));
            dgvSatisGecmis.Columns.Add("SiparisNo", "Sipariş");
            dgvSatisGecmis.Columns.Add("Tarih", "Tarih / Saat");
            dgvSatisGecmis.Columns.Add("Yontem", "Ödeme Yöntemi");
            dgvSatisGecmis.Columns.Add("OnayKodu", "Provizyon Kodu");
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
            dgvFireGecmis.Columns.Add("Maliyet", "Maliyet Zararı");
            dgvFireGecmis.Columns.Add("Aciklama", "Sebep");

            panel.Controls.Add(lblSatis);
            panel.Controls.Add(btnFisGor);
            panel.Controls.Add(dgvSatisGecmis);
            panel.Controls.Add(lblFire);
            panel.Controls.Add(dgvFireGecmis);
            return panel;
        }

        private DataGridView TabloOlustur()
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
            bool urunler = sekme == "Urunler";
            bool gecmis = sekme == "Gecmis";

            pnlFinans.Visible = finans;
            pnlStok.Visible = stok;
            pnlUrunler.Visible = urunler;
            pnlGecmis.Visible = gecmis;

            SekmeStiliUygula(btnSekmeFinans, finans);
            SekmeStiliUygula(btnSekmeStok, stok);
            SekmeStiliUygula(btnSekmeUrunler, urunler);
            SekmeStiliUygula(btnSekmeGecmis, gecmis);

            if (finans) FinansGuncelle();
            if (stok) StokTablosunuDoldur();
            if (urunler) UrunAnalizTablosunuDoldur();
            if (gecmis) GecmisTablolariniDoldur();
        }

        private void SekmeStiliUygula(Button btn, bool aktif)
        {
            btn.BackColor = aktif ? Tema.Karamel : Tema.KoyuSekme;
            btn.ForeColor = aktif ? Tema.YaziAcik : Tema.YaziAcikSoluk;
        }

        private void FinansGuncelle()
        {
            decimal ciro = _raporManager.ToplamCiroHesapla(_siparisler);
            decimal kdvHaricCiro = _raporManager.KdvHaricCiroHesapla(_siparisler);
            decimal urunMaliyeti = _urunManager.IkiBasamagaYuvarla(_raporManager.ToplamMaliyetHesapla(_siparisler));
            decimal fireMaliyeti = _urunManager.IkiBasamagaYuvarla(_fireManager.ToplamFireZarariHesapla(_fireler));
            decimal sabitGider = numSabitGider.Value;
            decimal netKar = _urunManager.IkiBasamagaYuvarla(_raporManager.NetKarHesapla(_siparisler, _fireler) - sabitGider);

            lblCiroDeger.Text = ParaFormatla(ciro);
            lblMaliyetDeger.Text = ParaFormatla(urunMaliyeti);
            lblFireDeger.Text = ParaFormatla(fireMaliyeti);
            lblNetKarDeger.Text = ParaFormatla(netKar);
            lblNetKarDeger.ForeColor = netKar >= 0 ? Tema.BasariYesili : Tema.KirmiziUyari;
            lblFinansBilgi.Text = $"KDV Hariç Ciro: {ParaFormatla(kdvHaricCiro)}  •  Net kâr, KDV hariç cirodan maliyet, fire ve sabit gider düşülerek hesaplanır.";

            dgvEnCokSatilan.Rows.Clear();
            List<UrunSatisOzeti> enCok = _raporManager.EnCokSatilanUrunleriGetir(_siparisler);
            foreach (UrunSatisOzeti ozet in enCok)
            {
                dgvEnCokSatilan.Rows.Add(
                    ozet.UrunAdi,
                    ozet.ToplamAdet,
                    ParaFormatla(ozet.ToplamSatis),
                    ParaFormatla(_urunManager.IkiBasamagaYuvarla(ozet.ToplamKar)));
            }
        }

        private void StokTablosunuDoldur()
        {
            dgvStok.Rows.Clear();
            foreach (hammadde h in _hammaddeler)
            {
                double kritikSinir = KritikSinirGetir(h);
                bool kritik = _stokManager.KritikStoktaMi(h, kritikSinir);
                decimal stokDegeri = _urunManager.IkiBasamagaYuvarla(_stokManager.StokDegeriHesapla(h));

                int satirNo = dgvStok.Rows.Add(
                    h.Ad,
                    h.StokMiktari.ToString("N2"),
                    kritikSinir.ToString("N2"),
                    h.Birim,
                    ParaFormatla(h.BirimMaliyet),
                    ParaFormatla(stokDegeri),
                    kritik ? "KRİTİK" : "Yeterli");

                if (kritik)
                {
                    dgvStok.Rows[satirNo].DefaultCellStyle.BackColor = Tema.KritikArkaPlan;
                    dgvStok.Rows[satirNo].DefaultCellStyle.ForeColor = Tema.KirmiziUyari;
                }
            }

            decimal toplamDeger = _urunManager.IkiBasamagaYuvarla(_stokManager.ToplamStokDegeriHesapla(_hammaddeler));
            lblStokMesaj.ForeColor = Tema.YaziSoluk;
            lblStokMesaj.Text = $"Toplam Stok Değeri: {ParaFormatla(toplamDeger)} (Kritik stok kırmızı gösterilir.)";
        }

        private void UrunAnalizTablosunuDoldur()
        {
            dgvUrunAnaliz.Rows.Clear();
            foreach (urun u in _urunler)
            {
                decimal maliyet = _urunManager.IkiBasamagaYuvarla(_urunManager.UrunMaliyetiHesapla(u, _hammaddeler));
                decimal kar = _urunManager.IkiBasamagaYuvarla(_urunManager.UrunKariHesapla(u, _hammaddeler, KdvOrani));

                int satirNo = dgvUrunAnaliz.Rows.Add(
                    UrunEtiketi(u),
                    ParaFormatla(u.SatisFiyatı),
                    ParaFormatla(maliyet),
                    ParaFormatla(kar));

                if (kar < 0m)
                {
                    dgvUrunAnaliz.Rows[satirNo].DefaultCellStyle.BackColor = Tema.KritikArkaPlan;
                    dgvUrunAnaliz.Rows[satirNo].DefaultCellStyle.ForeColor = Tema.KirmiziUyari;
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

            hammadde secili = _hammaddeler[indeks];
            double eklenecek = (double)numStokEkle.Value;
            if (!_stokManager.StokEkle(secili, eklenecek))
            {
                lblStokMesaj.ForeColor = Tema.KirmiziUyari;
                lblStokMesaj.Text = "Stok eklenemedi. Miktarı kontrol edin.";
                return;
            }

            StokTablosunuDoldur();
            if (indeks < dgvStok.Rows.Count)
            {
                dgvStok.Rows[indeks].Selected = true;
            }

            lblStokMesaj.ForeColor = Tema.BasariYesili;
            lblStokMesaj.Text = $"{secili.Ad} stoğuna {eklenecek:N2} {secili.Birim} eklendi.";
        }

        private void GecmisTablolariniDoldur()
        {
            dgvSatisGecmis.Rows.Clear();
            foreach (siparis s in _siparisler)
            {
                dgvSatisGecmis.Rows.Add(
                    $"#{s.Id}",
                    s.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    s.OdemeYontemi,
                    s.ProvizyonKodu,
                    ParaFormatla(s.GenelToplam));
            }

            dgvFireGecmis.Rows.Clear();
            foreach (fireKaydi f in _fireler)
            {
                dgvFireGecmis.Rows.Add(
                    f.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    f.HammaddeAdi,
                    $"{f.Miktar:N2} {f.Birim}",
                    ParaFormatla(f.MaliyetZarari),
                    f.Sebep);
            }
        }

        private void BtnFisGor_Click(object? sender, EventArgs e)
        {
            if (dgvSatisGecmis.CurrentRow == null || dgvSatisGecmis.CurrentRow.Index >= _siparisler.Count)
            {
                MessageBox.Show("Görüntülemek için önce bir satış kaydı seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            siparis secili = _siparisler[dgvSatisGecmis.CurrentRow.Index];
            string fisMetni;

            if (_fisMetinleri.ContainsKey(secili.Id))
            {
                fisMetni = _fisMetinleri[secili.Id];
            }
            else
            {
                fisMetni = $"Sipariş #{secili.Id}\r\nTarih: {secili.Tarih:dd.MM.yyyy HH:mm}\r\nÖdeme: {secili.OdemeYontemi}\r\nToplam: {ParaFormatla(secili.GenelToplam)}";
            }

            MessageBox.Show(fisMetni, $"Fiş — Sipariş #{secili.Id}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRaporKaydet_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog sfd = new()
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"SolivaKafe_Rapor_{DateTime.Now:yyyyMMdd_HHmm}.txt",
                Title = "Finans Raporunu Kaydet"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                string rapor = "====== SOLİVA KAFE POS — FİNANS RAPORU ======\r\n";
                rapor += $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}\r\n";
                rapor += $"Toplam Satış Adedi: {_siparisler.Count}\r\n";
                rapor += $"Toplam Fire Kaydı:  {_fireler.Count}\r\n";
                rapor += "---------------------------------------------\r\n";
                rapor += $"Toplam Ciro (KDV Dahil): {lblCiroDeger.Text}\r\n";
                rapor += $"Gerçek Ürün Maliyeti:    {lblMaliyetDeger.Text}\r\n";
                rapor += $"Toplam Fire Maliyeti:    {lblFireDeger.Text}\r\n";
                rapor += $"Sabit Gider:             {ParaFormatla(numSabitGider.Value)}\r\n";
                rapor += $"NET KÂR / ZARAR:         {lblNetKarDeger.Text}\r\n";
                rapor += "=============================================";

                File.WriteAllText(sfd.FileName, rapor, Encoding.UTF8);
                MessageBox.Show("Finans raporu başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ParaFormatla(decimal tutar)
        {
            return $"{tutar:N2} TL";
        }
    }
}
