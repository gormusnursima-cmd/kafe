using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Kafe.UI
{
    public partial class AnaKasaFormu : Form
    {
        private const decimal KdvOrani = 0.10m;
        private static readonly CultureInfo TrKultur = new("tr-TR");

        private readonly List<UrunSatiri> _tumUrunler = new();
        private readonly List<SepetKalemi> _sepet = new();
        private readonly Dictionary<int, Label> _kartAdetEtiketleri = new();
        private readonly System.Windows.Forms.Timer _saatTimer = new();

        private readonly List<FireBildirimFormu.HammaddeSecenek> _hammaddeler = FireBildirimFormu.VarsayilanHammaddeleriOlustur();
        private readonly List<YoneticiPaneliFormu.SatisKaydi> _satisGecmisi = new();
        private readonly List<FireBildirimFormu.FireSatiri> _fireKayitlari = new();

        private string _seciliKategori = "Tümü";
        private int _siparisNo = 1042;
        private decimal _sonGenelToplam;

        public AnaKasaFormu()
        {
            InitializeComponent();
        }

        private void AnaKasaFormu_Load(object? sender, EventArgs e)
        {
            GorunumuHazirla();
            UrunleriYukle();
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
            return (int)Math.Round(piksel * (DeviceDpi / 96f));
        }

        private void GorunumuHazirla()
        {
            btnNavMenu.UseMnemonic = false;

            foreach (Button btn in new[]
            {
                btnNavMenu, btnNavFire, btnNavYonetici,
                btnKatTumu, btnKatSicak, btnKatSoguk, btnKatCay, btnKatYiyecek, btnKatTatli,
                btnNakitOdeme, btnKartOdeme, btnNfcOdeme
            })
            {
                Tema.KoseYuvarlat(btn, S(7));
            }

            Tema.KoseYuvarlat(lblSiparisNo, S(6));
            Tema.KoseYuvarlat(pnlSepetListeKapsayici, S(8));
            Tema.KoseYuvarlat(pnlOzetKart, S(8));

            pnlAramaKutusu.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, pnlAramaKutusu.ClientRectangle, Tema.UstBar, Tema.KoyuKenarlik, S(6));
            };

            btnNakitOdeme.MouseEnter += (_, _) => btnNakitOdeme.BackColor = Tema.KaramelHover;
            btnNakitOdeme.MouseLeave += (_, _) => btnNakitOdeme.BackColor = Tema.Karamel;
            btnKartOdeme.MouseEnter += (_, _) => btnKartOdeme.BackColor = Tema.KoyuButonHover;
            btnKartOdeme.MouseLeave += (_, _) => btnKartOdeme.BackColor = Tema.KoyuButon;
            btnNfcOdeme.MouseEnter += (_, _) => btnNfcOdeme.BackColor = Tema.KoyuButonHover;
            btnNfcOdeme.MouseLeave += (_, _) => btnNfcOdeme.BackColor = Tema.KoyuButon;

            KategoriStilleriniGuncelle();
            SiparisBasliginiGuncelle();
        }

        private void SaatGuncelle()
        {
            lblTarihSaat.Text = DateTime.Now.ToString("dd.MM.yyyy — HH:mm", TrKultur);
        }

        private void SiparisBasliginiGuncelle()
        {
            lblSiparisNo.Text = $"Sipariş: #{_siparisNo}";
            lblSepetBaslik.Text = $"AKTİF SEPET (Sipariş #{_siparisNo})";
        }

        // Geçici örnek ürünler: Kafe.BLL hazır olduğunda bu metot veritabanından/BLL'den çekecek.
        private void UrunleriYukle()
        {
            _tumUrunler.Clear();
            _tumUrunler.AddRange(new[]
            {
                new UrunSatiri { Id = 1, Ad = "Caffe Latte", AltKategori = "Sıcak Kahve", Kategori = "Sıcak İçecekler", Fiyat = 135m, Stok = 40 },
                new UrunSatiri { Id = 2, Ad = "Ice Caffe Latte", AltKategori = "Soğuk Kahve", Kategori = "Soğuk İçecekler", Fiyat = 135m, Stok = 40 },
                new UrunSatiri { Id = 3, Ad = "Filtre Kahve", AltKategori = "Sıcak Kahve", Kategori = "Sıcak İçecekler", Fiyat = 115m, Stok = 40 },
                new UrunSatiri { Id = 4, Ad = "Ice Americano", AltKategori = "Soğuk Kahve", Kategori = "Soğuk İçecekler", Fiyat = 110m, Stok = 40 },
                new UrunSatiri { Id = 5, Ad = "Matcha", AltKategori = "Sıcak İçecek", Kategori = "Sıcak İçecekler", Fiyat = 135m, Stok = 25 },
                new UrunSatiri { Id = 6, Ad = "Karamel Macchiato", AltKategori = "Sıcak Kahve", Kategori = "Sıcak İçecekler", Fiyat = 155m, Stok = 30 },
                new UrunSatiri { Id = 7, Ad = "Çay", AltKategori = "Çay", Kategori = "Çaylar", Fiyat = 55m, Stok = 60 },
                new UrunSatiri { Id = 8, Ad = "Tereyağlı Kruvasan", AltKategori = "Unlu Mamul", Kategori = "Yiyecekler", Fiyat = 125m, Stok = 20 },
                new UrunSatiri { Id = 9, Ad = "Brownie", AltKategori = "Tatlı", Kategori = "Tatlılar", Fiyat = 115m, Stok = 20 },
                new UrunSatiri { Id = 10, Ad = "Peynirli Sandviç", AltKategori = "Yiyecek", Kategori = "Yiyecekler", Fiyat = 110m, Stok = 20 },
                new UrunSatiri { Id = 11, Ad = "Cookie", AltKategori = "Tatlı", Kategori = "Tatlılar", Fiyat = 115m, Stok = 25 },
                new UrunSatiri { Id = 12, Ad = "Limonlu Cheesecake", AltKategori = "Tatlı", Kategori = "Tatlılar", Fiyat = 145m, Stok = 15 }
            });
        }

        private void KategoriButonu_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is string kategori)
            {
                _seciliKategori = kategori;
                KategoriStilleriniGuncelle();
                UrunKartlariniOlustur();
            }
        }

        private void KategoriStilleriniGuncelle()
        {
            Button[] butonlar = { btnKatTumu, btnKatSicak, btnKatSoguk, btnKatCay, btnKatYiyecek, btnKatTatli };
            foreach (Button btn in butonlar)
            {
                bool aktif = btn.Tag is string kat && kat == _seciliKategori;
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

            string arama = txtUrunAra.Text.Trim().ToLower(TrKultur);

            IEnumerable<UrunSatiri> filtrelenmis = _tumUrunler.Where(u =>
            {
                bool kategoriUygun = _seciliKategori == "Tümü" || u.Kategori == _seciliKategori;
                bool aramaUygun = string.IsNullOrEmpty(arama)
                    || u.Ad.ToLower(TrKultur).Contains(arama)
                    || u.AltKategori.ToLower(TrKultur).Contains(arama);
                return kategoriUygun && aramaUygun;
            });

            foreach (UrunSatiri urun in filtrelenmis)
            {
                flpUrunler.Controls.Add(TekUrunKartiOlustur(urun));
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

        private Control TekUrunKartiOlustur(UrunSatiri urun)
        {
            int kartW = S(200);
            int kartH = S(142);

            KartPanel kart = new()
            {
                BackColor = Tema.ArkaPlan,
                Size = new Size(kartW, kartH),
                Margin = new Padding(0, 0, S(12), S(10)),
                Cursor = Cursors.Hand,
                Tag = urun.Id
            };

            kart.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, kart.ClientRectangle, Tema.KartArkaPlan, Tema.KartKenarlik, S(10));
            };

            Label lblAltKat = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(14), S(10)),
                Size = new Size(kartW - S(28), S(17)),
                Text = urun.AltKategori,
                Cursor = Cursors.Hand
            };

            Label lblAd = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Location = new Point(S(14), S(28)),
                Size = new Size(kartW - S(28), S(25)),
                Text = urun.Ad,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label lblFiyat = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(14), S(58)),
                Size = new Size(S(96), S(26)),
                Text = ParaFormatla(urun.Fiyat),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            lblFiyat.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, lblFiyat.ClientRectangle, Tema.Karamel, null, S(6));
                TextRenderer.DrawText(
                    e.Graphics,
                    lblFiyat.Text,
                    lblFiyat.Font,
                    lblFiyat.ClientRectangle,
                    lblFiyat.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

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
            Tema.KoseYuvarlat(btnEksi, S(6));
            btnEksi.Click += (_, _) => SepettenAzalt(urun.Id);

            int mevcutAdet = _sepet.FirstOrDefault(x => x.UrunId == urun.Id)?.Adet ?? 0;

            Label lblAdet = new()
            {
                Name = "lblAdet",
                BackColor = Tema.KartArkaPlan,
                ForeColor = mevcutAdet > 0 ? Tema.Karamel : Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(58), S(96)),
                Size = new Size(kartW - S(116), S(32)),
                Text = mevcutAdet.ToString(),
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblAdet.Paint += (_, e) =>
            {
                int adetDeger = int.TryParse(lblAdet.Text, out int v) ? v : 0;
                Color kenar = adetDeger > 0 ? Tema.Karamel : Tema.KartKenarlik;
                Tema.YuvarlatilmisKutuCiz(e.Graphics, lblAdet.ClientRectangle, Tema.KartArkaPlan, kenar, S(6));
                TextRenderer.DrawText(
                    e.Graphics,
                    lblAdet.Text,
                    lblAdet.Font,
                    lblAdet.ClientRectangle,
                    lblAdet.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            _kartAdetEtiketleri[urun.Id] = lblAdet;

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
            Tema.KoseYuvarlat(btnArti, S(6));
            btnArti.Click += (_, _) => SepeteEkle(urun.Id);

            void KartaTiklandi(object? _, EventArgs __) => SepeteEkle(urun.Id);
            kart.Click += KartaTiklandi;
            lblAltKat.Click += KartaTiklandi;
            lblAd.Click += KartaTiklandi;
            lblFiyat.Click += KartaTiklandi;

            kart.Controls.Add(lblAltKat);
            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(btnEksi);
            kart.Controls.Add(lblAdet);
            kart.Controls.Add(btnArti);

            kart.Resize += (_, _) =>
            {
                lblAltKat.Width = kart.Width - S(28);
                lblAd.Width = kart.Width - S(28);
                lblAdet.Width = Math.Max(S(36), kart.Width - S(116));
                btnArti.Left = kart.Width - S(50);
            };

            return kart;
        }

        private void UrunKartlariniOlculendir()
        {
            List<KartPanel> kartlar = flpUrunler.Controls.OfType<KartPanel>().ToList();
            if (kartlar.Count == 0)
            {
                return;
            }

            int bosluk = S(12);
            int kullanilabilir = flpUrunler.ClientSize.Width - flpUrunler.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - S(2);
            int kolon = kullanilabilir >= S(740) ? 4 : (kullanilabilir >= S(520) ? 3 : 2);
            int kartGenislik = Math.Max(S(165), (kullanilabilir - (kolon * bosluk)) / kolon);
            int kartYukseklik = S(142);

            flpUrunler.SuspendLayout();
            foreach (KartPanel kart in kartlar)
            {
                kart.Size = new Size(kartGenislik, kartYukseklik);
                kart.Invalidate(true);
            }
            flpUrunler.ResumeLayout();
        }

        private void SepeteEkle(int urunId)
        {
            UrunSatiri? urun = _tumUrunler.FirstOrDefault(u => u.Id == urunId);
            if (urun == null)
            {
                return;
            }

            SepetKalemi? mevcut = _sepet.FirstOrDefault(s => s.UrunId == urunId);
            int yeniAdet = (mevcut?.Adet ?? 0) + 1;

            if (yeniAdet > urun.Stok)
            {
                MessageBox.Show($"{urun.Ad} için stok yetersiz! (Mevcut stok: {urun.Stok})", "Stok Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mevcut != null)
            {
                mevcut.Adet = yeniAdet;
            }
            else
            {
                _sepet.Add(new SepetKalemi
                {
                    UrunId = urun.Id,
                    UrunAdi = urun.Ad,
                    BirimFiyat = urun.Fiyat,
                    Adet = 1
                });
            }

            SepetiYenile();
        }

        private void SepettenAzalt(int urunId)
        {
            SepetKalemi? mevcut = _sepet.FirstOrDefault(s => s.UrunId == urunId);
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
            _sepet.RemoveAll(s => s.UrunId == urunId);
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
                    Size = new Size(Math.Max(S(200), flpSepetListesi.ClientSize.Width - S(8)), S(90))
                };
                flpSepetListesi.Controls.Add(lblBos);
            }
            else
            {
                foreach (SepetKalemi kalem in _sepet)
                {
                    decimal satirTutar = kalem.BirimFiyat * kalem.Adet;
                    genelToplam += satirTutar;
                    flpSepetListesi.Controls.Add(SepetSatiriOlustur(kalem, satirTutar));
                }
            }

            flpSepetListesi.ResumeLayout();
            SepetSatirlariniOlculendir();

            foreach (var cift in _kartAdetEtiketleri)
            {
                int adet = _sepet.FirstOrDefault(s => s.UrunId == cift.Key)?.Adet ?? 0;
                cift.Value.Text = adet.ToString();
                cift.Value.ForeColor = adet > 0 ? Tema.Karamel : Tema.YaziKoyu;
                cift.Value.Invalidate();
            }

            _sonGenelToplam = genelToplam;
            decimal araToplam = Math.Round(genelToplam / (1m + KdvOrani), 2);
            decimal kdv = genelToplam - araToplam;

            lblAraToplamDeger.Text = ParaFormatla(araToplam);
            lblKdvDeger.Text = ParaFormatla(kdv);
            lblGenelToplamDeger.Text = ParaFormatla(genelToplam);
        }

        private Control SepetSatiriOlustur(SepetKalemi kalem, decimal satirTutar)
        {
            int genislik = Math.Max(S(240), flpSepetListesi.ClientSize.Width - S(4));

            Panel satir = new()
            {
                BackColor = Tema.KartArkaPlan,
                Size = new Size(genislik, S(36)),
                Margin = new Padding(0, 0, 0, S(2)),
                Tag = kalem.UrunId
            };
            satir.Paint += (_, e) =>
            {
                using Pen kalemCizgi = new(Tema.SepetCizgi, 1);
                e.Graphics.DrawLine(kalemCizgi, 0, satir.Height - 1, satir.Width, satir.Height - 1);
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
            return satir;
        }

        private void SepetSatirlariniOlculendir()
        {
            int genislik = Math.Max(S(220), flpSepetListesi.ClientSize.Width - S(4));
            foreach (Control ctrl in flpSepetListesi.Controls)
            {
                if (ctrl is Panel satir)
                {
                    satir.Width = genislik;
                    if (satir.Controls["lblAd"] is Label ad) ad.Width = Math.Max(S(80), genislik - S(132));
                    if (satir.Controls["lblTutar"] is Label tutar) tutar.Left = genislik - S(124);
                    if (satir.Controls["btnSil"] is Button sil) sil.Left = genislik - S(32);
                    satir.Invalidate();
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
                OdemeBaslat("Kart / PIN");
            }
            else if (e.KeyCode == Keys.F7)
            {
                e.Handled = true;
                OdemeBaslat("Temassız NFC");
            }
        }

        private void btnNakitOdeme_Click(object? sender, EventArgs e) => OdemeBaslat("Nakit");
        private void btnKartOdeme_Click(object? sender, EventArgs e) => OdemeBaslat("Kart / PIN");
        private void btnNfcOdeme_Click(object? sender, EventArgs e) => OdemeBaslat("Temassız NFC");

        private void OdemeBaslat(string yontem)
        {
            if (_sepet.Count == 0)
            {
                MessageBox.Show("Sepetiniz boş. Önce soldaki menüden ürün ekleyin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<PosOdemeFormu.OzetKalem> ozetKalemler = _sepet
                .Select(s => new PosOdemeFormu.OzetKalem
                {
                    UrunAdi = s.UrunAdi,
                    Adet = s.Adet,
                    BirimFiyat = s.BirimFiyat
                })
                .ToList();

            using PosOdemeFormu odemeFormu = new(_siparisNo, _sonGenelToplam, yontem, ozetKalemler);
            if (odemeFormu.ShowDialog(this) == DialogResult.OK)
            {
                _satisGecmisi.Add(new YoneticiPaneliFormu.SatisKaydi
                {
                    SiparisNo = _siparisNo,
                    Tarih = odemeFormu.SonOdemeZamani,
                    OdemeYontemi = odemeFormu.SecilenOdemeYontemi,
                    OnayKodu = odemeFormu.OnayKodu,
                    Tutar = _sonGenelToplam,
                    FisMetni = odemeFormu.FisMetni
                });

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

            StringBuilder fis = new();
            fis.AppendLine("====== KIYI KAFE POS v1.0 ======");
            fis.AppendLine($"Sipariş No: #{_siparisNo}");
            fis.AppendLine($"Tarih: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", TrKultur)}");
            fis.AppendLine($"Çalışan: {lblCalisan.Text.Replace("Çalışan: ", "")}");
            fis.AppendLine("--------------------------------");
            foreach (SepetKalemi kalem in _sepet)
            {
                fis.AppendLine($"{kalem.Adet}x {kalem.UrunAdi,-18} {ParaFormatla(kalem.BirimFiyat * kalem.Adet)}");
            }
            fis.AppendLine("--------------------------------");
            fis.AppendLine($"Ara Toplam:          {lblAraToplamDeger.Text}");
            fis.AppendLine($"KDV (%10):           {lblKdvDeger.Text}");
            fis.AppendLine($"GENEL TOPLAM:        {lblGenelToplamDeger.Text}");
            fis.AppendLine("================================");

            MessageBox.Show(fis.ToString(), "Bilgi Fişi Önizleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNavMenu_Click(object? sender, EventArgs e)
        {
            // Zaten Menü & Kasa ekranındayız.
        }

        private void btnNavFire_Click(object? sender, EventArgs e)
        {
            using FireBildirimFormu fireFormu = new(_hammaddeler);
            fireFormu.ShowDialog(this);

            if (fireFormu.KaydedilenFireler.Count > 0)
            {
                _fireKayitlari.AddRange(fireFormu.KaydedilenFireler);
            }
        }

        private void btnNavYonetici_Click(object? sender, EventArgs e)
        {
            using YoneticiGirisFormu girisFormu = new();
            if (girisFormu.ShowDialog(this) == DialogResult.OK && girisFormu.GirisBasarili)
            {
                using YoneticiPaneliFormu panelFormu = new(_hammaddeler, _satisGecmisi, _fireKayitlari);
                panelFormu.ShowDialog(this);
            }
        }

        private static string ParaFormatla(decimal tutar)
        {
            return $"{tutar.ToString("N2", TrKultur)} TL";
        }

        private sealed class KartPanel : Panel
        {
            public KartPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        private sealed class UrunSatiri
        {
            public int Id { get; set; }
            public string Ad { get; set; } = string.Empty;
            public string AltKategori { get; set; } = string.Empty;
            public string Kategori { get; set; } = string.Empty;
            public decimal Fiyat { get; set; }
            public int Stok { get; set; }
        }

        private sealed class SepetKalemi
        {
            public int UrunId { get; set; }
            public string UrunAdi { get; set; } = string.Empty;
            public decimal BirimFiyat { get; set; }
            public int Adet { get; set; }
        }
    }
}