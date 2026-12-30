using Kafe.BLL;
using Kafe.Entities;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System;
using System.Collections.Generic;


namespace Kafe.UI
{
    public partial class PosOdemeFormu : Form
    {
        private readonly int _siparisNo;
        private readonly decimal _genelToplam;
        private readonly string _baslangicYontemi;
        private readonly List<siparisKalemi> _kalemler;
        private readonly List<urun> _urunler;
        private readonly List<hammadde> _hammaddeler;
        private readonly SiparisManager _siparisManager;
        private readonly UrunManager _urunManager;

        private string _aktifYontem = "Nakit";

        private Button btnSekmeNakit = null!;
        private Button btnSekmeKart = null!;
        private Button btnSekmeNfc = null!;

        private Panel pnlNakit = null!;
        private Panel pnlKart = null!;
        private Panel pnlNfc = null!;

        private NumericUpDown numVerilen = null!;
        private Label lblParaUstuKutusu = null!;
        private Label lblNakitUyari = null!;

        private TextBox txtPin = null!;
        private Label lblKartUyari = null!;

        private Label lblNfcUyari = null!;

        public decimal VerilenNakit { get; private set; }
        public decimal ParaUstu { get; private set; }
        public siparis? OlusanSiparis { get; private set; }
        public odeme? OlusanOdeme { get; private set; }
        public string FisMetni { get; private set; } = "";

        public PosOdemeFormu()
            : this(
                1042,
                new List<siparisKalemi>(),
                new List<urun>(),
                new List<hammadde>(),
                new SiparisManager(new stokManager(), new UrunManager(new stokManager()), new PosManager()),
                new UrunManager(new stokManager()),
                "Nakit")
        {
        }

        public PosOdemeFormu(
            int siparisNo,
            List<siparisKalemi> kalemler,
            List<urun> urunler,
            List<hammadde> hammaddeler,
            SiparisManager siparisManager,
            UrunManager urunManager,
            string baslangicYontemi)
        {
            InitializeComponent();
            _siparisNo = siparisNo;
            _kalemler = kalemler ?? new List<siparisKalemi>();
            _urunler = urunler ?? new List<urun>();
            _hammaddeler = hammaddeler ?? new List<hammadde>();
            _siparisManager = siparisManager;
            _urunManager = urunManager;
            _baslangicYontemi = string.IsNullOrWhiteSpace(baslangicYontemi) ? "Nakit" : baslangicYontemi;

            decimal toplam = 0m;
            foreach (siparisKalemi kalem in _kalemler)
            {
                toplam += kalem.BirimSatisFiyati * kalem.Adet;
            }
            _genelToplam = toplam;

            StartPosition = FormStartPosition.CenterParent;
            Load += PosOdemeFormu_Load;
        }

        private int S(int piksel)
        {
            return (int)(piksel * (DeviceDpi / 96f) + 0.5f);
        }

        private decimal AraliktaTut(decimal deger, decimal min, decimal max)
        {
            if (deger < min)
            {
                return min;
            }
            if (deger > max)
            {
                return max;
            }
            return deger;
        }

        private void PosOdemeFormu_Load(object? sender, EventArgs e)
        {
            TasarimiOlustur();
            SekmeSec(_baslangicYontemi);
            ParaUstuGuncelle();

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
            Text = "Soliva Kafe POS — Ödeme Ekranı";
            ClientSize = new Size(S(600), S(540));

            Panel pnlUst = new()
            {
                BackColor = Tema.UstBar,
                Dock = DockStyle.Top,
                Height = S(70)
            };

            Label lblBaslik = new()
            {
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(S(22), S(12)),
                Size = new Size(S(556), S(26)),
                Text = "POS Ödeme Terminali"
            };

            Label lblAltBaslik = new()
            {
                ForeColor = Tema.YaziAcikSoluk,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(S(22), S(39)),
                Size = new Size(S(556), S(20)),
                Text = "Nakit, 4 haneli Kart / PIN veya Temassız NFC ile ödemeyi tamamlayın."
            };

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);

            Panel pnlOzet = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(S(22), S(84)),
                Size = new Size(S(556), S(56))
            };

            int toplamAdet = 0;
            foreach (siparisKalemi k in _kalemler)
            {
                toplamAdet += k.Adet;
            }

            string siparisBilgi = toplamAdet > 0
                ? $"Sipariş #{_siparisNo}  •  {toplamAdet} ürün"
                : $"Sipariş #{_siparisNo}";

            Label lblOzetSiparis = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(S(18), S(10)),
                Size = new Size(S(230), S(36)),
                Text = siparisBilgi,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblOzetToplam = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.Karamel,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                Location = new Point(S(256), S(8)),
                Size = new Size(S(282), S(40)),
                Text = $"TOPLAM: {ParaFormatla(_genelToplam)}",
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlOzet.Controls.Add(lblOzetSiparis);
            pnlOzet.Controls.Add(lblOzetToplam);

            Panel pnlSekmeler = new()
            {
                BackColor = Tema.ArkaPlan,
                Location = new Point(S(22), S(152)),
                Size = new Size(S(556), S(42))
            };

            btnSekmeNakit = SekmeButonuOlustur("Nakit", 0, S(178));
            btnSekmeKart = SekmeButonuOlustur("Kart / PIN", S(189), S(178));
            btnSekmeNfc = SekmeButonuOlustur("Temassız NFC", S(378), S(178));

            btnSekmeNakit.Click += (_, _) => SekmeSec("Nakit");
            btnSekmeKart.Click += (_, _) => SekmeSec("KartPIN");
            btnSekmeNfc.Click += (_, _) => SekmeSec("Temassiz");

            pnlSekmeler.Controls.Add(btnSekmeNakit);
            pnlSekmeler.Controls.Add(btnSekmeKart);
            pnlSekmeler.Controls.Add(btnSekmeNfc);

            Panel pnlIcerik = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(S(22), S(204)),
                Size = new Size(S(556), S(270))
            };

            pnlNakit = NakitPaneliOlustur();
            pnlKart = KartPaneliOlustur();
            pnlNfc = NfcPaneliOlustur();

            pnlIcerik.Controls.Add(pnlNakit);
            pnlIcerik.Controls.Add(pnlKart);
            pnlIcerik.Controls.Add(pnlNfc);

            Label lblAltBilgi = new()
            {
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(22), S(486)),
                Size = new Size(S(396), S(38)),
                Text = "ESC ile iptal edebilirsiniz. Ödeme onaylandığında stoktan otomatik düşülür.",
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnIptal = new()
            {
                BackColor = Tema.KoyuButon,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(428), S(486)),
                Size = new Size(S(150), S(38)),
                Text = "Vazgeç"
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.MouseEnter += (_, _) => btnIptal.BackColor = Tema.KoyuButonHover;
            btnIptal.MouseLeave += (_, _) => btnIptal.BackColor = Tema.KoyuButon;

            Controls.Add(lblAltBilgi);
            Controls.Add(btnIptal);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlSekmeler);
            Controls.Add(pnlOzet);
            Controls.Add(pnlUst);

            CancelButton = btnIptal;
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
                Location = new Point(sol, 0),
                Size = new Size(genislik, S(40)),
                Text = yazi
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Panel NakitPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.KartArkaPlan,
                Location = new Point(S(14), S(12)),
                Size = new Size(S(528), S(246))
            };

            Label lblAciklama = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(0, S(4)),
                Size = new Size(S(240), S(22)),
                Text = "Alınan Nakit Tutar (TL)"
            };

            numVerilen = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Increment = 10m,
                Location = new Point(0, S(31)),
                Maximum = 100000m,
                Minimum = 0m,
                Size = new Size(S(220), S(34)),
                TextAlign = HorizontalAlignment.Right
            };
            numVerilen.Value = AraliktaTut(_genelToplam, numVerilen.Minimum, numVerilen.Maximum);
            numVerilen.ValueChanged += (_, _) => ParaUstuGuncelle();

            lblParaUstuKutusu = new Label
            {
                BackColor = Tema.ArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Tema.BasariYesili,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(S(240), S(22)),
                Size = new Size(S(288), S(50)),
                Text = "Para Üstü: 0,00 TL",
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblHizli = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(0, S(76)),
                Size = new Size(S(240), S(18)),
                Text = "Hızlı Tutar Seçimi:"
            };

            string[] etiketler = { "Tam", "100 TL", "200 TL", "500 TL", "1000 TL" };
            decimal[] tutarlar = { _genelToplam, 100m, 200m, 500m, 1000m };

            for (int i = 0; i < etiketler.Length; i++)
            {
                decimal tutar = tutarlar[i];
                Button btnHizli = new()
                {
                    BackColor = Tema.KoyuSekme,
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Tema.YaziAcik,
                    Location = new Point(i * S(107), S(96)),
                    Size = new Size(S(99), S(36)),
                    Text = etiketler[i]
                };
                btnHizli.FlatAppearance.BorderSize = 0;
                btnHizli.MouseEnter += (_, _) => btnHizli.BackColor = Tema.KoyuButonHover;
                btnHizli.MouseLeave += (_, _) => btnHizli.BackColor = Tema.KoyuSekme;
                btnHizli.Click += (_, _) =>
                {
                    numVerilen.Value = AraliktaTut(tutar, numVerilen.Minimum, numVerilen.Maximum);
                    ParaUstuGuncelle();
                };
                panel.Controls.Add(btnHizli);
            }

            lblNakitUyari = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(0, S(142)),
                Size = new Size(S(528), S(32)),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Button btnNakitOnay = OnayButonuOlustur("NAKİT ÖDEMEYİ ONAYLA", 0, S(184), S(528));
            btnNakitOnay.Click += BtnNakitOnay_Click;

            panel.Controls.Add(lblAciklama);
            panel.Controls.Add(numVerilen);
            panel.Controls.Add(lblParaUstuKutusu);
            panel.Controls.Add(lblHizli);
            panel.Controls.Add(lblNakitUyari);
            panel.Controls.Add(btnNakitOnay);
            return panel;
        }

        private Panel KartPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.KartArkaPlan,
                Location = new Point(S(14), S(12)),
                Size = new Size(S(528), S(246))
            };

            Label lblBilgi = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(0, S(8)),
                Size = new Size(S(254), S(36)),
                Text = "Kartı takın ve 4 haneli şifrenizi (PIN) girin."
            };

            Label lblPinEtiket = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(0, S(50)),
                Size = new Size(S(246), S(20)),
                Text = "4 Haneli PIN"
            };

            txtPin = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(0, S(72)),
                MaxLength = 4,
                PasswordChar = '●',
                Size = new Size(S(246), S(38)),
                TextAlign = HorizontalAlignment.Center
            };
            txtPin.KeyPress += (_, e) =>
            {
                if (e.KeyChar != '\b' && (e.KeyChar < '0' || e.KeyChar > '9'))
                {
                    e.Handled = true;
                }
            };

            lblKartUyari = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(0, S(120)),
                Size = new Size(S(254), S(54)),
                Text = "Herhangi bir 4 haneli rakam PIN ile POS simülasyonu onaylanır."
            };

            Button btnKartOnay = OnayButonuOlustur("KART / PIN ONAYLA", 0, S(184), S(246));
            btnKartOnay.Click += BtnKartOnay_Click;

            string[] tuslar = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "←" };
            for (int i = 0; i < tuslar.Length; i++)
            {
                int satir = i / 3;
                int sutun = i % 3;
                string tus = tuslar[i];
                Color varsayilanRenk = (tus == "C" || tus == "←") ? Tema.KoyuSekme : Tema.KoyuButon;

                Button btnTus = new()
                {
                    BackColor = varsayilanRenk,
                    Cursor = Cursors.Hand,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", tus == "←" ? 13F : 12F, FontStyle.Bold),
                    ForeColor = Tema.YaziAcik,
                    Location = new Point(S(276) + sutun * S(87), S(14) + satir * S(56)),
                    Size = new Size(S(78), S(48)),
                    Text = tus
                };
                btnTus.FlatAppearance.BorderSize = 0;
                btnTus.MouseEnter += (_, _) => btnTus.BackColor = Tema.KoyuButonHover;
                btnTus.MouseLeave += (_, _) => btnTus.BackColor = varsayilanRenk;
                btnTus.Click += (_, _) => TusTakimi_Click(tus);
                panel.Controls.Add(btnTus);
            }

            panel.Controls.Add(lblBilgi);
            panel.Controls.Add(lblPinEtiket);
            panel.Controls.Add(txtPin);
            panel.Controls.Add(lblKartUyari);
            panel.Controls.Add(btnKartOnay);
            return panel;
        }

        private Panel NfcPaneliOlustur()
        {
            Panel panel = new()
            {
                BackColor = Tema.KartArkaPlan,
                Location = new Point(S(14), S(12)),
                Size = new Size(S(528), S(246))
            };

            Panel pnlNfcKutu = new()
            {
                BackColor = Tema.ArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(S(64), S(10)),
                Size = new Size(S(400), S(106))
            };

            Label lblNfcIkon = new()
            {
                BackColor = Tema.ArkaPlan,
                ForeColor = Tema.Karamel,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                Location = new Point(S(16), S(18)),
                Size = new Size(S(368), S(38)),
                Text = "((   NFC   ))",
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblNfcMetin = new()
            {
                BackColor = Tema.ArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(16), S(58)),
                Size = new Size(S(368), S(32)),
                Text = "Kartınızı veya telefonunuzu okuyucuya yaklaştırın",
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlNfcKutu.Controls.Add(lblNfcIkon);
            pnlNfcKutu.Controls.Add(lblNfcMetin);

            Label lblNfcBilgi = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(S(24), S(126)),
                Size = new Size(S(480), S(22)),
                Text = "Temassız ödeme simülasyonu — tek dokunuşla onaylanır.",
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblNfcUyari = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.BasariYesili,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(S(24), S(150)),
                Size = new Size(S(480), S(26)),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnNfcOnay = OnayButonuOlustur("TEMASSIZ NFC İLE ÖDE", S(64), S(184), S(400));
            btnNfcOnay.Click += BtnNfcOnay_Click;

            panel.Controls.Add(pnlNfcKutu);
            panel.Controls.Add(lblNfcBilgi);
            panel.Controls.Add(lblNfcUyari);
            panel.Controls.Add(btnNfcOnay);
            return panel;
        }

        private Button OnayButonuOlustur(string yazi, int sol, int ust, int genislik)
        {
            Button btn = new()
            {
                BackColor = Tema.Karamel,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(sol, ust),
                Size = new Size(genislik, S(46)),
                Text = yazi
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (_, _) => btn.BackColor = Tema.KaramelHover;
            btn.MouseLeave += (_, _) => btn.BackColor = Tema.Karamel;
            return btn;
        }

        private void SekmeSec(string yontem)
        {
            string kucuk = yontem.ToLower();
            if (kucuk.Contains("kart") || kucuk.Contains("pin"))
            {
                _aktifYontem = "KartPIN";
            }
            else if (kucuk.Contains("nfc") || kucuk.Contains("temass"))
            {
                _aktifYontem = "Temassiz";
            }
            else
            {
                _aktifYontem = "Nakit";
            }

            bool nakit = _aktifYontem == "Nakit";
            bool kart = _aktifYontem == "KartPIN";
            bool nfc = _aktifYontem == "Temassiz";

            pnlNakit.Visible = nakit;
            pnlKart.Visible = kart;
            pnlNfc.Visible = nfc;

            SekmeStiliUygula(btnSekmeNakit, nakit);
            SekmeStiliUygula(btnSekmeKart, kart);
            SekmeStiliUygula(btnSekmeNfc, nfc);

            if (nakit)
            {
                numVerilen.Focus();
            }
            else if (kart)
            {
                txtPin.Focus();
            }
        }

        private static void SekmeStiliUygula(Button btn, bool aktif)
        {
            btn.BackColor = aktif ? Tema.Karamel : Tema.KoyuSekme;
            btn.ForeColor = aktif ? Tema.YaziAcik : Tema.YaziAcikSoluk;
            btn.Font = new Font("Segoe UI", 9.5F, aktif ? FontStyle.Bold : FontStyle.Regular);
        }

        private void ParaUstuGuncelle()
        {
            decimal fark = numVerilen.Value - _genelToplam;
            if (fark >= 0)
            {
                lblParaUstuKutusu.ForeColor = Tema.BasariYesili;
                lblParaUstuKutusu.Text = $"Para Üstü: {ParaFormatla(fark)}";
                lblNakitUyari.Text = "";
            }
            else
            {
                decimal eksik = -fark;
                lblParaUstuKutusu.ForeColor = Tema.KirmiziUyari;
                lblParaUstuKutusu.Text = $"Eksik: {ParaFormatla(eksik)}";
                lblNakitUyari.ForeColor = Tema.KirmiziUyari;
                lblNakitUyari.Text = "Alınan tutar toplam tutardan az olamaz.";
            }
        }

        private void TusTakimi_Click(string tus)
        {
            if (tus == "C")
            {
                txtPin.Clear();
            }
            else if (tus == "←")
            {
                if (txtPin.Text.Length > 0)
                {
                    txtPin.Text = txtPin.Text.Substring(0, txtPin.Text.Length - 1);
                }
            }
            else if (txtPin.Text.Length < 4)
            {
                txtPin.Text += tus;
            }

            txtPin.SelectionStart = txtPin.Text.Length;
            txtPin.Focus();
        }

        private bool PinRakamMi(string pin)
        {
            if (pin.Length != 4)
            {
                return false;
            }

            foreach (char karakter in pin)
            {
                if (karakter < '0' || karakter > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private void BtnNakitOnay_Click(object? sender, EventArgs e)
        {
            if (numVerilen.Value < _genelToplam)
            {
                lblNakitUyari.ForeColor = Tema.KirmiziUyari;
                lblNakitUyari.Text = $"Yetersiz tutar! En az {ParaFormatla(_genelToplam)} girilmelidir.";
                numVerilen.Focus();
                return;
            }

            VerilenNakit = numVerilen.Value;
            ParaUstu = numVerilen.Value - _genelToplam;
            OdemeTamamla("Nakit", "");
        }

        private void BtnKartOnay_Click(object? sender, EventArgs e)
        {
            string pin = txtPin.Text.Trim();
            if (!PinRakamMi(pin))
            {
                lblKartUyari.ForeColor = Tema.KirmiziUyari;
                lblKartUyari.Text = "Lütfen tam olarak 4 haneli rakamdan oluşan PIN girin.";
                txtPin.Focus();
                return;
            }

            OdemeTamamla("KartPIN", pin);
        }

        private void BtnNfcOnay_Click(object? sender, EventArgs e)
        {
            lblNfcUyari.Text = "Temassız ödeme onaylanıyor...";
            OdemeTamamla("Temassiz", "");
        }

        private void OdemeTamamla(string bllYontem, string girilenPin)
        {
            SiparisSonucu sonuc = _siparisManager.SiparisTamamla(
                _siparisNo,
                _kalemler,
                _urunler,
                _hammaddeler,
                bllYontem,
                girilenPin);

            if (sonuc == null || !sonuc.BasariliMi || sonuc.Siparis == null)
            {
                string hataMesaji = sonuc != null ? sonuc.Mesaj : "Ödeme tamamlanamadı.";
                MessageBox.Show(hataMesaji, "Ödeme Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OlusanSiparis = sonuc.Siparis;
            OlusanOdeme = sonuc.Odeme;

            string fis = "";
            fis += "====== SOLİVA KAFE POS ======\r\n";
            fis += $"Sipariş No: #{OlusanSiparis.Id}\r\n";
            fis += $"Onay Kodu:  {OlusanSiparis.ProvizyonKodu}\r\n";
            fis += $"Tarih:      {OlusanSiparis.Tarih:dd.MM.yyyy HH:mm}\r\n";
            fis += $"Ödeme Tipi: {OlusanSiparis.OdemeYontemi}\r\n";
            fis += "-----------------------------\r\n";

            if (OlusanSiparis.Kalemler != null)
            {
                foreach (siparisKalemi kalem in OlusanSiparis.Kalemler)
                {
                    decimal satirTutar = kalem.BirimSatisFiyati * kalem.Adet;
                    string ad = kalem.UrunAdi ?? "";
                    fis += $"{kalem.Adet}x {ad.PadRight(20)} {ParaFormatla(satirTutar)}\r\n";
                }
            }

            fis += "-----------------------------\r\n";
            fis += $"Ara Toplam:   {ParaFormatla(OlusanSiparis.AraToplam)}\r\n";
            fis += $"KDV (%10):    {ParaFormatla(OlusanSiparis.KdvTutari)}\r\n";
            fis += $"GENEL TOPLAM: {ParaFormatla(OlusanSiparis.GenelToplam)}\r\n";

            if (bllYontem == "Nakit")
            {
                fis += $"Alınan Nakit: {ParaFormatla(VerilenNakit)}\r\n";
                fis += $"Para Üstü:    {ParaFormatla(ParaUstu)}\r\n";
            }

            fis += "=============================";
            FisMetni = fis;

            MessageBox.Show(FisMetni, "Ödeme Onaylandı — Satış Fişi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string ParaFormatla(decimal tutar)
        {
            return $"{tutar:N2} TL";
        }

        private void PosOdemeFormu_Load_1(object sender, EventArgs e)
        {

        }
    }
}