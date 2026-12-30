using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Kafe.BLL;
using Kafe.DAL;
using Kafe.Entities;

namespace Kafe.UI
{
    public partial class AnaKasaFormu : Form
    {
        private const decimal KdvOrani = 0.10m;

        private readonly stokManager _stokManager = new();
        private readonly UrunManager _urunManager;
        private readonly fireManager _fireManager;
        private readonly IPosServisi _posServisi = new PosManager();
        private readonly SiparisManager _siparisManager;
        private readonly KullaniciManager _kullaniciManager = new();
        private readonly RaporManager _raporManager = new();

        private List<hammadde> _hammaddeler = new();
        private List<urun> _tumUrunler = new();
        private List<kullanici> _kullanicilar = new();
        private readonly List<siparisKalemi> _sepet = new();
        private readonly Dictionary<int, Label> _kartAdetEtiketleri = new();
        private readonly System.Windows.Forms.Timer _saatTimer = new();

        private readonly List<siparis> _satisGecmisi = new();
        private readonly List<fireKaydi> _fireKayitlari = new();
        private readonly Dictionary<int, string> _fisMetinleri = new();

        private string _seciliKategori = "Tümü";
        private int _siparisNo = 1042;
        private decimal _sonGenelToplam;

        public AnaKasaFormu()
        {
            InitializeComponent();
            _urunManager = new UrunManager(_stokManager);
            _fireManager = new fireManager(_stokManager);
            _siparisManager = new SiparisManager(_stokManager, _urunManager, _posServisi);
        }

        private void AnaKasaFormu_Load(object? sender, EventArgs e)
        {
            GorunumuHazirla();
            VerileriYukle();
            SaatGuncelle();

            _saatTimer.Interval = 1000;
            _saatTimer.Tick += (_, _) => SaatGuncelle();
            _saatTimer.Start();

            flpUrunler.Resize += (_, _) => UrunKartlariniOlculendir();
            flpSepetListesi.Resize += (_, _) => SepetSatirlariniOlculendir();

            UrunKartlariniOlustur();
            SepetiYenile();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _saatTimer.Stop();
            _saatTimer.Dispose();
            base.OnFormClosed(e);
        }

        private int S(int piksel)
        {
            return (int)(piksel * (DeviceDpi / 96f) + 0.5f);
        }

        private static int EnBuyuk(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            return b;
        }

        private void GorunumuHazirla()
        {
            btnNavMenu.UseMnemonic = false;
            pnlAramaKutusu.BorderStyle = BorderStyle.FixedSingle;

            btnNakitOdeme.MouseEnter += (_, _) => btnNakitOdeme.BackColor = Tema.KaramelHover;
            btnNakitOdeme.MouseLeave += (_, _) => btnNakitOdeme.BackColor = Tema.Karamel;
            btnKartOdeme.MouseEnter += (_, _) => btnKartOdeme.BackColor = Tema.KoyuButonHover;
            btnKartOdeme.MouseLeave += (_, _) => btnKartOdeme.BackColor = Tema.KoyuButon;
            btnNfcOdeme.MouseEnter += (_, _) => btnNfcOdeme.BackColor = Tema.KoyuButonHover;
            btnNfcOdeme.MouseLeave += (_, _) => btnNfcOdeme.BackColor = Tema.KoyuButon;

            KategoriStilleriniGuncelle();
            SiparisBasliginiGuncelle();
        }

        private void VerileriYukle()
        {
            _hammaddeler = KafeVericontext.Hammeddeler;
            _tumUrunler = KafeVericontext.Urunler;
            _kullanicilar = KafeVericontext.Kullanicilar;
        }

        private void SaatGuncelle()
        {
            lblTarihSaat.Text = DateTime.Now.ToString("dd.MM.yyyy — HH:mm");
        }

        private void SiparisBasliginiGuncelle()
        {
            lblSiparisNo.Text = $"Sipariş: #{_siparisNo}";
            lblSepetBaslik.Text = $"AKTİF SEPET (Sipariş #{_siparisNo})";
        }

        private string UrunEtiketiOlustur(urun u)
        {
            if (u is icecek ic && !string.IsNullOrWhiteSpace(ic.Boyut))
            {
                return $"{u.Ad} ({ic.Boyut})";
            }
            return u.Ad ?? "";
        }

        private string UrunKategorisiGetir(urun u)
        {
            string ad = (u.Ad ?? "").ToLower();
            if (u is icecek ic)
            {
                if (ad.Contains("çay") || ad.Contains("cay"))
                {
                    return "Çaylar";
                }
                return ic.SıcakMi ? "Sıcak İçecekler" : "Soğuk İçecekler";
            }

            if (ad.Contains("brownie") || ad.Contains("cookie") || ad.Contains("cheesecake")
                || ad.Contains("waffle") || ad.Contains("tatlı") || ad.Contains("tatli")
                || ad.Contains("pasta") || ad.Contains("kek"))
            {
                return "Tatlılar";
            }

            return "Yiyecekler";
        }

        private string UrunAltKategorisiGetir(urun u)
        {
            string ad = (u.Ad ?? "").ToLower();
            if (u is icecek ic)
            {
                string boyut = !string.IsNullOrWhiteSpace(ic.Boyut) ? $" • {ic.Boyut}" : "";
                if (ad.Contains("çay") || ad.Contains("cay"))
                {
                    return $"Çay{boyut}";
                }
                return (ic.SıcakMi ? "Sıcak İçecek" : "Soğuk İçecek") + boyut;
            }

            return UrunKategorisiGetir(u) == "Tatlılar" ? "Tatlı" : "Yiyecek";
        }

        private siparisKalemi? SepetKalemiBul(int urunId)
        {
            foreach (siparisKalemi s in _sepet)
            {
                if (s.UrunId == urunId)
                {
                    return s;
                }
            }
            return null;
        }

        private int SepettekiAdetiGetir(int urunId)
        {
            siparisKalemi? kalem = SepetKalemiBul(urunId);
            if (kalem == null)
            {
                return 0;
            }
            return kalem.Adet;
        }

        private void KategoriButonu_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                _seciliKategori = btn.Tag.ToString() ?? "Tümü";
                KategoriStilleriniGuncelle();
                UrunKartlariniOlustur();
            }
        }

        private void KategoriStilleriniGuncelle()
        {
            Button[] butonlar = { btnKatTumu, btnKatSicak, btnKatSoguk, btnKatCay, btnKatYiyecek, btnKatTatli };
            foreach (Button btn in butonlar)
            {
                bool aktif = btn.Tag != null && btn.Tag.ToString() == _seciliKategori;
                btn.BackColor = aktif ? Tema.Karamel : Tema.KoyuSekme;
                btn.ForeColor = aktif ? Tema.YaziAcik : Tema.YaziAcikSoluk;
                btn.Font = new Font("Segoe UI", 9F, aktif ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void txtUrunAra_TextChanged(object? sender, EventArgs e)
        {
            UrunKartlariniOlustur();
        }

        private void UrunKartlariniOlustur()
        {
            flpUrunler.SuspendLayout();
            flpUrunler.Controls.Clear();
            _kartAdetEtiketleri.Clear();

            string arama = txtUrunAra.Text.Trim().ToLower();

            foreach (urun u in _tumUrunler)
            {
                string kategori = UrunKategorisiGetir(u);
                string altKategori = UrunAltKategorisiGetir(u);
                string ad = UrunEtiketiOlustur(u);

                bool kategoriUygun = _seciliKategori == "Tümü" || kategori == _seciliKategori;
                bool aramaUygun = string.IsNullOrEmpty(arama)
                    || ad.ToLower().Contains(arama)
                    || altKategori.ToLower().Contains(arama);

                if (kategoriUygun && aramaUygun)
                {
                    flpUrunler.Controls.Add(TekUrunKartiOlustur(u));
                }
            }

            if (flpUrunler.Controls.Count == 0)
            {
                Label lblBos = new()
                {
                    Text = "Aramanıza uygun ürün bulunamadı.",
                    ForeColor = Tema.YaziSoluk,
                    Font = new Font("Segoe UI", 11F),
                    AutoSize = true,
                    Margin = new Padding(S(8), S(20), 0, 0)
                };
                flpUrunler.Controls.Add(lblBos);
            }

            flpUrunler.ResumeLayout();
            UrunKartlariniOlculendir();
        }

        private Control TekUrunKartiOlustur(urun secilenUrun)
        {
            int kartW = S(200);
            int kartH = S(142);

            Panel kart = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(kartW, kartH),
                Margin = new Padding(0, 0, S(12), S(10)),
                Cursor = Cursors.Hand,
                Tag = secilenUrun.Id
            };

            Label lblAltKat = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(14), S(10)),
                Size = new Size(kartW - S(28), S(17)),
                Text = UrunAltKategorisiGetir(secilenUrun),
                Cursor = Cursors.Hand
            };

            Label lblAd = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Location = new Point(S(14), S(28)),
                Size = new Size(kartW - S(28), S(25)),
                Text = UrunEtiketiOlustur(secilenUrun),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label lblFiyat = new()
            {
                BackColor = Tema.Karamel,
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(14), S(58)),
                Size = new Size(S(96), S(26)),
                Text = ParaFormatla(secilenUrun.SatisFiyatı),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            Button btnBilgi = new()
            {
                BackColor = Tema.ArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(kartW - S(42), S(58)),
                Size = new Size(S(28), S(26)),
                Text = "i",
                Cursor = Cursors.Hand
            };
            btnBilgi.FlatAppearance.BorderSize = 1;
            btnBilgi.FlatAppearance.BorderColor = Tema.KartKenarlik;
            btnBilgi.Click += (_, _) => UrunIcerikGoster(secilenUrun);

            Button btnEksi = new()
            {
                BackColor = Tema.KoyuButon,
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(S(14), S(96)),
                Size = new Size(S(36), S(32)),
                Text = "−",
                Cursor = Cursors.Hand
            };
            btnEksi.FlatAppearance.BorderSize = 0;
            btnEksi.Click += (_, _) => SepettenAzalt(secilenUrun.Id);

            int mevcutAdet = SepettekiAdetiGetir(secilenUrun.Id);

            Label lblAdet = new()
            {
                Name = "lblAdet",
                BackColor = Tema.ArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = mevcutAdet > 0 ? Tema.Karamel : Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(58), S(96)),
                Size = new Size(kartW - S(116), S(32)),
                Text = mevcutAdet.ToString(),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _kartAdetEtiketleri[secilenUrun.Id] = lblAdet;

            Button btnArti = new()
            {
                Name = "btnArti",
                BackColor = Tema.KoyuButon,
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(kartW - S(50), S(96)),
                Size = new Size(S(36), S(32)),
                Text = "+",
                Cursor = Cursors.Hand
            };
            btnArti.FlatAppearance.BorderSize = 0;
            btnArti.Click += (_, _) => SepeteEkle(secilenUrun.Id);

            kart.Click += (_, _) => SepeteEkle(secilenUrun.Id);
            lblAltKat.Click += (_, _) => SepeteEkle(secilenUrun.Id);
            lblAd.Click += (_, _) => SepeteEkle(secilenUrun.Id);
            lblFiyat.Click += (_, _) => SepeteEkle(secilenUrun.Id);

            kart.Controls.Add(lblAltKat);
            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(btnBilgi);
            kart.Controls.Add(btnEksi);
            kart.Controls.Add(lblAdet);
            kart.Controls.Add(btnArti);

            kart.Resize += (_, _) =>
            {
                lblAltKat.Width = kart.Width - S(28);
                lblAd.Width = kart.Width - S(28);
                btnBilgi.Left = kart.Width - S(42);
                lblAdet.Width = EnBuyuk(S(36), kart.Width - S(116));
                btnArti.Left = kart.Width - S(50);
            };

            return kart;
        }

        private void UrunIcerikGoster(urun secilenUrun)
        {
            string ozet = _urunManager.UrunIcerikOzetiGetir(secilenUrun, _hammaddeler);
            MessageBox.Show(ozet, $"Ürün İçeriği — {UrunEtiketiOlustur(secilenUrun)}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UrunKartlariniOlculendir()
        {
            List<Panel> kartlar = new();
            foreach (Control ctrl in flpUrunler.Controls)
            {
                if (ctrl is Panel p)
                {
                    kartlar.Add(p);
                }
            }

            if (kartlar.Count == 0)
            {
                return;
            }

            int bosluk = S(12);
            int kullanilabilir = flpUrunler.ClientSize.Width - flpUrunler.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - S(2);
            int kolon = kullanilabilir >= S(740) ? 4 : (kullanilabilir >= S(520) ? 3 : 2);
            int kartGenislik = EnBuyuk(S(165), (kullanilabilir - (kolon * bosluk)) / kolon);
            int kartYukseklik = S(142);

            flpUrunler.SuspendLayout();
            foreach (Panel kart in kartlar)
            {
                kart.Size = new Size(kartGenislik, kartYukseklik);
            }
            flpUrunler.ResumeLayout();
        }

        private void SepeteEkle(int urunId)
        {
            urun secilenUrun = _urunManager.UrunBul(_tumUrunler, urunId);
            if (secilenUrun == null)
            {
                return;
            }

            siparisKalemi? mevcut = SepetKalemiBul(urunId);
            int yeniAdet = (mevcut?.Adet ?? 0) + 1;

            List<siparisKalemi> testSepet = new();
            foreach (siparisKalemi s in _sepet)
            {
                siparisKalemi kopya = new();
                kopya.UrunId = s.UrunId;
                kopya.UrunAdi = s.UrunAdi;
                kopya.Adet = s.UrunId == urunId ? yeniAdet : s.Adet;
                kopya.BirimSatisFiyati = s.BirimSatisFiyati;
                kopya.BirimMaliyet = s.BirimMaliyet;
                testSepet.Add(kopya);
            }

            if (mevcut == null)
            {
                siparisKalemi? testKalem = _siparisManager.KalemOlustur(secilenUrun, yeniAdet, _hammaddeler);
                if (testKalem == null)
                {
                    return;
                }
                testSepet.Add(testKalem);
            }
            List<ReceteKalemi> gerekenler = _siparisManager.GerekenHammaddeleriHesapla(testSepet, _tumUrunler, _hammaddeler);
            foreach (ReceteKalemi r in gerekenler)
            {
                hammadde h = _urunManager.HammaddeBul(_hammaddeler, r.HammaddeId);
                if (h != null && !_stokManager.YeterliStokVarMi(h, r.Miktar))
                {
                    MessageBox.Show(
                        $"Yetersiz stok: {h.Ad}\r\nGereken: {r.Miktar:N2} {h.Birim} — Mevcut: {h.StokMiktari:N2} {h.Birim}",
                        "Stok Uyarısı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

        }

            if (mevcut != null)
            {
                mevcut.Adet = yeniAdet;
            }
            else
            {
                siparisKalemi? yeniKalem = _siparisManager.KalemOlustur(secilenUrun, 1, _hammaddeler);
                if (yeniKalem != null)
                {
                    _sepet.Add(yeniKalem);
                }
            }

            SepetiYenile();
        }

        private void SepettenAzalt(int urunId)
        {
            siparisKalemi? mevcut = SepetKalemiBul(urunId);
            if (mevcut == null)
            {
                return;
            }

            if (mevcut.Adet > 1)
            {
                mevcut.Adet--;
            }
            else
            {
                _sepet.Remove(mevcut);
            }

            SepetiYenile();
        }

        private void SepettenSatirSil(int urunId)
        {
            siparisKalemi? mevcut = SepetKalemiBul(urunId);
            if (mevcut != null)
            {
                _sepet.Remove(mevcut);
            }
            SepetiYenile();
        }

        private void SepetiYenile()
        {
            flpSepetListesi.SuspendLayout();
            flpSepetListesi.Controls.Clear();

            decimal genelToplam = 0m;

            if (_sepet.Count == 0)
            {
                Label lblBos = new()
                {
                    Text = "Sepetiniz boş.\nSoldan ürün seçerek ekleyebilirsiniz.",
                    ForeColor = Tema.YaziSoluk,
                    Font = new Font("Segoe UI", 9.5F),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(EnBuyuk(S(200), flpSepetListesi.ClientSize.Width - S(8)), S(90))
                };
                flpSepetListesi.Controls.Add(lblBos);
            }
            else
            {
                foreach (siparisKalemi kalem in _sepet)
                {
                    decimal satirTutar = kalem.BirimSatisFiyati * kalem.Adet;
                    genelToplam += satirTutar;
                    flpSepetListesi.Controls.Add(SepetSatiriOlustur(kalem, satirTutar));
                }
            }

            flpSepetListesi.ResumeLayout();
            SepetSatirlariniOlculendir();

            foreach (urun u in _tumUrunler)
            {
                if (_kartAdetEtiketleri.ContainsKey(u.Id))
                {
                    int adet = SepettekiAdetiGetir(u.Id);
                    Label lbl = _kartAdetEtiketleri[u.Id];
                    lbl.Text = adet.ToString();
                    lbl.ForeColor = adet > 0 ? Tema.Karamel : Tema.YaziKoyu;
                }
            }

            _sonGenelToplam = genelToplam;
            decimal araToplam = _urunManager.IkiBasamagaYuvarla(genelToplam / (1m + KdvOrani));
            decimal kdv = genelToplam - araToplam;

            lblAraToplamDeger.Text = ParaFormatla(araToplam);
            lblKdvDeger.Text = ParaFormatla(kdv);
            lblGenelToplamDeger.Text = ParaFormatla(genelToplam);
        }

        private Control SepetSatiriOlustur(siparisKalemi kalem, decimal satirTutar)
        {
            int genislik = EnBuyuk(S(240), flpSepetListesi.ClientSize.Width - S(4));

            Panel satir = new()
            {
                BackColor = Tema.KartArkaPlan,
                Size = new Size(genislik, S(36)),
                Margin = new Padding(0, 0, 0, S(2)),
                Tag = kalem.UrunId
            };

            Panel cizgi = new()
            {
                BackColor = Tema.SepetCizgi,
                Dock = DockStyle.Bottom,
                Height = 1
            };

            Label lblAd = new()
            {
                Name = "lblAd",
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(S(4), S(3)),
                Size = new Size(genislik - S(132), S(28)),
                Text = $"{kalem.Adet}x {kalem.UrunAdi}",
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label lblTutar = new()
            {
                Name = "lblTutar",
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(genislik - S(124), S(3)),
                Size = new Size(S(88), S(28)),
                Text = ParaFormatla(satirTutar),
                TextAlign = ContentAlignment.MiddleRight
            };

            Button btnSil = new()
            {
                Name = "btnSil",
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(genislik - S(32), S(4)),
                Size = new Size(S(28), S(26)),
                Text = "×",
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.MouseEnter += (_, _) => btnSil.ForeColor = Tema.KirmiziUyari;
            btnSil.MouseLeave += (_, _) => btnSil.ForeColor = Tema.YaziSoluk;
            btnSil.Click += (_, _) => SepettenSatirSil(kalem.UrunId);

            satir.Controls.Add(lblAd);
            satir.Controls.Add(lblTutar);
            satir.Controls.Add(btnSil);
            satir.Controls.Add(cizgi);
            return satir;
        }

        private void SepetSatirlariniOlculendir()
        {
            int genislik = EnBuyuk(S(220), flpSepetListesi.ClientSize.Width - S(4));
            foreach (Control ctrl in flpSepetListesi.Controls)
            {
                if (ctrl is Panel satir)
                {
                    satir.Width = genislik;
                    if (satir.Controls["lblAd"] is Label ad) ad.Width = EnBuyuk(S(80), genislik - S(132));
                    if (satir.Controls["lblTutar"] is Label tutar) tutar.Left = genislik - S(124);
                    if (satir.Controls["btnSil"] is Button sil) sil.Left = genislik - S(32);
                }
            }
        }

        private void AnaKasaFormu_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                OdemeBaslat("Nakit");
            }
            else if (e.KeyCode == Keys.F6)
            {
                e.Handled = true;
                OdemeBaslat("KartPIN");
            }
            else if (e.KeyCode == Keys.F7)
            {
                e.Handled = true;
                OdemeBaslat("Temassiz");
            }
        }

        private void btnNakitOdeme_Click(object? sender, EventArgs e) => OdemeBaslat("Nakit");
        private void btnKartOdeme_Click(object? sender, EventArgs e) => OdemeBaslat("KartPIN");
        private void btnNfcOdeme_Click(object? sender, EventArgs e) => OdemeBaslat("Temassiz");

        private void OdemeBaslat(string yontem)
        {
            if (_sepet.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş. Önce soldaki menüden ürün ekleyin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using PosOdemeFormu odemeFormu = new(
                _siparisNo,
                _sepet,
                _tumUrunler,
                _hammaddeler,
                _siparisManager,
                _urunManager,
                yontem);

            if (odemeFormu.ShowDialog(this) == DialogResult.OK && odemeFormu.OlusanSiparis != null)
            {
                _satisGecmisi.Add(odemeFormu.OlusanSiparis);
                _fisMetinleri[odemeFormu.OlusanSiparis.Id] = odemeFormu.FisMetni;

                _siparisNo++;
                _sepet.Clear();
                SiparisBasliginiGuncelle();
                SepetiYenile();
            }
        }

        private void btnSepetiTemizle_Click(object? sender, EventArgs e)
        {
            if (_sepet.Count == 0)
            {
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Sepetteki tüm ürünler silinsin mi?",
                "Sepeti Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                _sepet.Clear();
                SepetiYenile();
            }
        }

        private void btnBilgiFisi_Click(object? sender, EventArgs e)
        {
            if (_sepet.Count == 0)
            {
                MessageBox.Show("Bilgi fişi oluşturmak için sepette en az bir ürün olmalı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fis = "";
            fis += "====== SOLİVA KAFE POS ======\r\n";
            fis += $"Sipariş No: #{_siparisNo}\r\n";
            fis += $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}\r\n";
            fis += $"Çalışan: {lblCalisan.Text.Replace("Çalışan: ", "")}\r\n";
            fis += "-----------------------------\r\n";
            foreach (siparisKalemi kalem in _sepet)
            {
                string ad = kalem.UrunAdi ?? "";
                fis += $"{kalem.Adet}x {ad.PadRight(20)} {ParaFormatla(kalem.BirimSatisFiyati * kalem.Adet)}\r\n";
            }
            fis += "-----------------------------\r\n";
            fis += $"Ara Toplam:          {lblAraToplamDeger.Text}\r\n";
            fis += $"KDV (%10):           {lblKdvDeger.Text}\r\n";
            fis += $"GENEL TOPLAM:        {lblGenelToplamDeger.Text}\r\n";
            fis += "=============================";

            MessageBox.Show(fis, "Bilgi Fişi Önizleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNavMenu_Click(object? sender, EventArgs e)
        {
        }

        private void btnNavFire_Click(object? sender, EventArgs e)
        {
            using FireBildirimFormu fireFormu = new(_hammaddeler, _fireManager, _stokManager);
            fireFormu.ShowDialog(this);

            if (fireFormu.KaydedilenFireler.Count > 0)
            {
                foreach (fireKaydi kayit in fireFormu.KaydedilenFireler)
                {
                    _fireKayitlari.Add(kayit);
                }
            }
        }

        private void btnNavYonetici_Click(object? sender, EventArgs e)
        {
            using YoneticiGirisFormu girisFormu = new(_kullanicilar, _kullaniciManager);
            if (girisFormu.ShowDialog(this) == DialogResult.OK && girisFormu.GirisBasarili)
            {
                using YoneticiPaneliFormu panelFormu = new(
                    _hammaddeler,
                    _tumUrunler,
                    _satisGecmisi,
                    _fireKayitlari,
                    _fisMetinleri,
                    _stokManager,
                    _fireManager,
                    _urunManager,
                    _raporManager);
                panelFormu.ShowDialog(this);
            }
        }

        private void flpUrunler_Paint(object sender, PaintEventArgs e)
        {
        }

        private static string ParaFormatla(decimal tutar)
        {
            return $"{tutar:N2} TL";
        }
    }
}