using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Kafe.UI
{
    public partial class FireBildirimFormu : Form
    {
        private static readonly CultureInfo TrKultur = new("tr-TR");
        private static readonly Color BasariYesili = Color.FromArgb(34, 139, 84);

        private readonly List<HammaddeSecenek> _hammaddeler;

        private ComboBox cmbHammadde = null!;
        private NumericUpDown numMiktar = null!;
        private Label lblBirim = null!;
        private Label lblMaliyetRozet = null!;
        private TextBox txtAciklama = null!;
        private Label lblMesaj = null!;
        private Button btnKaydet = null!;
        private Button btnKapat = null!;

        public List<FireSatiri> KaydedilenFireler { get; } = new();

        public FireBildirimFormu() : this(null)
        {
        }

        public FireBildirimFormu(List<HammaddeSecenek>? hammaddeler)
        {
            InitializeComponent();
            _hammaddeler = hammaddeler ?? VarsayilanHammaddeleriOlustur();
            StartPosition = FormStartPosition.CenterParent;
            Load += FireBildirimFormu_Load;
        }

        private int S(int piksel)
        {
            return (int)Math.Round(piksel * (DeviceDpi / 96f));
        }

        private void FireBildirimFormu_Load(object? sender, EventArgs e)
        {
            TasarimiOlustur();
            ListeyiYenile(0);
            MaliyetiGuncelle();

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
            Text = "Kıyı Kafe POS — Fire Bildirimi";
            ClientSize = new Size(S(560), S(570));

            // Üst lacivert başlık alanı
            Panel pnlUst = new()
            {
                BackColor = Tema.UstBar,
                Dock = DockStyle.Top,
                Height = S(74)
            };

            Label lblBaslik = new()
            {
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(S(22), S(14)),
                Size = new Size(S(516), S(28)),
                Text = "▲  Fire Bildirimi"
            };

            Label lblAltBaslik = new()
            {
                ForeColor = Tema.YaziAcikSoluk,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(S(22), S(42)),
                Size = new Size(S(516), S(22)),
                Text = "Bozulan, dökülen veya zayi olan hammaddeyi buradan kaydedin."
            };

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);

            // Beyaz kart alanı
            Panel pnlKart = new()
            {
                BackColor = Tema.ArkaPlan,
                Location = new Point(S(22), S(94)),
                Size = new Size(S(516), S(454))
            };
            pnlKart.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, pnlKart.ClientRectangle, Tema.KartArkaPlan, Tema.KartKenarlik, S(10));
            };

            Label lblHammadde = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(24), S(20)),
                Size = new Size(S(468), S(22)),
                Text = "Hammadde / Ürün Seçimi"
            };

            cmbHammadde = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(S(24), S(45)),
                Size = new Size(S(468), S(32))
            };
            cmbHammadde.SelectedIndexChanged += (_, _) =>
            {
                BirimVeMaliyetiGuncelle();
            };

            Label lblMiktar = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(24), S(92)),
                Size = new Size(S(200), S(22)),
                Text = "Fire Miktarı"
            };

            numMiktar = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 10.5F),
                Increment = 1m,
                Location = new Point(S(24), S(117)),
                Maximum = 9999m,
                Minimum = 0.01m,
                Size = new Size(S(145), S(30)),
                Value = 1m
            };
            numMiktar.ValueChanged += (_, _) => MaliyetiGuncelle();

            lblBirim = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(177), S(117)),
                Size = new Size(S(65), S(30)),
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblMaliyetRozet = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.Karamel,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(S(250), S(112)),
                Size = new Size(S(242), S(38)),
                Text = "Tahmini Maliyet: 0,00 TL",
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblMaliyetRozet.Paint += (_, e) =>
            {
                Tema.YuvarlatilmisKutuCiz(e.Graphics, lblMaliyetRozet.ClientRectangle, Tema.ArkaPlan, Tema.KartKenarlik, S(7));
                TextRenderer.DrawText(
                    e.Graphics,
                    lblMaliyetRozet.Text,
                    lblMaliyetRozet.Font,
                    lblMaliyetRozet.ClientRectangle,
                    lblMaliyetRozet.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            Label lblAciklama = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(24), S(166)),
                Size = new Size(S(468), S(22)),
                Text = "Açıklama / Fire Sebebi"
            };

            txtAciklama = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(S(24), S(191)),
                Multiline = true,
                PlaceholderText = "Örn: Süt son kullanma tarihi geçti, bardak döküldü...",
                Size = new Size(S(468), S(86))
            };

            lblMesaj = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(S(24), S(289)),
                Size = new Size(S(468), S(44)),
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnKaydet = new Button
            {
                BackColor = Tema.Karamel,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(24), S(345)),
                Size = new Size(S(290), S(44)),
                Text = "FİRE KAYDET"
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.MouseEnter += (_, _) => btnKaydet.BackColor = Tema.KaramelHover;
            btnKaydet.MouseLeave += (_, _) => btnKaydet.BackColor = Tema.Karamel;
            btnKaydet.Click += BtnKaydet_Click;
            Tema.KoseYuvarlat(btnKaydet, S(7));

            btnKapat = new Button
            {
                BackColor = Tema.KoyuButon,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(328), S(345)),
                Size = new Size(S(164), S(44)),
                Text = "Kapat"
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.MouseEnter += (_, _) => btnKapat.BackColor = Tema.KoyuButonHover;
            btnKapat.MouseLeave += (_, _) => btnKapat.BackColor = Tema.KoyuButon;
            Tema.KoseYuvarlat(btnKapat, S(7));

            Label lblBilgiNotu = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(24), S(402)),
                Size = new Size(S(468), S(36)),
                Text = "Not: Kaydedilen fireler stoktan düşülür ve yönetici panelindeki fire raporuna eklenir."
            };

            pnlKart.Controls.Add(lblHammadde);
            pnlKart.Controls.Add(cmbHammadde);
            pnlKart.Controls.Add(lblMiktar);
            pnlKart.Controls.Add(numMiktar);
            pnlKart.Controls.Add(lblBirim);
            pnlKart.Controls.Add(lblMaliyetRozet);
            pnlKart.Controls.Add(lblAciklama);
            pnlKart.Controls.Add(txtAciklama);
            pnlKart.Controls.Add(lblMesaj);
            pnlKart.Controls.Add(btnKaydet);
            pnlKart.Controls.Add(btnKapat);
            pnlKart.Controls.Add(lblBilgiNotu);

            Controls.Add(pnlKart);
            Controls.Add(pnlUst);

            CancelButton = btnKapat;
        }

        private void ListeyiYenile(int seciliIndeks)
        {
            cmbHammadde.DataSource = null;
            cmbHammadde.DataSource = _hammaddeler;
            if (_hammaddeler.Count > 0)
            {
                cmbHammadde.SelectedIndex = Math.Clamp(seciliIndeks, 0, _hammaddeler.Count - 1);
            }
            BirimVeMaliyetiGuncelle();
        }

        private void BirimVeMaliyetiGuncelle()
        {
            if (cmbHammadde.SelectedItem is HammaddeSecenek secili)
            {
                lblBirim.Text = secili.Birim;
            }
            else
            {
                lblBirim.Text = string.Empty;
            }
            MaliyetiGuncelle();
        }

        private void MaliyetiGuncelle()
        {
            if (cmbHammadde.SelectedItem is HammaddeSecenek secili)
            {
                decimal tutar = Math.Round(numMiktar.Value * secili.BirimMaliyet, 2);
                lblMaliyetRozet.Text = $"Tahmini Maliyet: {tutar.ToString("N2", TrKultur)} TL";
            }
            else
            {
                lblMaliyetRozet.Text = "Tahmini Maliyet: 0,00 TL";
            }
            lblMaliyetRozet.Invalidate();
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (cmbHammadde.SelectedItem is not HammaddeSecenek secili)
            {
                MesajGoster("Lütfen listeden bir hammadde veya ürün seçin.", false);
                return;
            }

            decimal miktar = numMiktar.Value;
            if (miktar <= 0)
            {
                MesajGoster("Fire miktarı 0'dan büyük olmalıdır.", false);
                return;
            }

            if (miktar > secili.Stok)
            {
                MesajGoster($"Yetersiz stok! Mevcut miktar: {secili.Stok:N2} {secili.Birim}.", false);
                return;
            }

            string aciklama = txtAciklama.Text.Trim();
            if (string.IsNullOrEmpty(aciklama))
            {
                MesajGoster("Lütfen fire sebebini / açıklamasını yazın.", false);
                txtAciklama.Focus();
                return;
            }

            int seciliIndeks = cmbHammadde.SelectedIndex;
            decimal maliyet = Math.Round(miktar * secili.BirimMaliyet, 2);

            // Geçici demo işlemi: Kafe.BLL hazır olduğunda burada FireBildir() çağrılacak.
            secili.Stok -= miktar;
            KaydedilenFireler.Add(new FireSatiri
            {
                Tarih = DateTime.Now,
                HammaddeId = secili.Id,
                HammaddeAdi = secili.Ad,
                Miktar = miktar,
                Birim = secili.Birim,
                Maliyet = maliyet,
                Aciklama = aciklama
            });

            ListeyiYenile(seciliIndeks);
            txtAciklama.Clear();
            numMiktar.Value = 1m;
            MesajGoster($"Fire kaydedildi: {miktar:N2} {secili.Birim} {secili.Ad} ({maliyet:N2} TL).", true);
        }

        private void MesajGoster(string metin, bool basarili)
        {
            lblMesaj.ForeColor = basarili ? BasariYesili : Tema.KirmiziUyari;
            lblMesaj.Text = metin;
        }

        public static List<HammaddeSecenek> VarsayilanHammaddeleriOlustur()
        {
            return new List<HammaddeSecenek>
            {
                new() { Id = 1, Ad = "Süt", Birim = "lt", Stok = 20m, KritikStok = 5m, BirimMaliyet = 42m },
                new() { Id = 2, Ad = "Espresso Çekirdeği", Birim = "gr", Stok = 2500m, KritikStok = 500m, BirimMaliyet = 0.95m },
                new() { Id = 3, Ad = "Filtre Kahve", Birim = "gr", Stok = 1500m, KritikStok = 300m, BirimMaliyet = 0.80m },
                new() { Id = 4, Ad = "Matcha Tozu", Birim = "gr", Stok = 400m, KritikStok = 100m, BirimMaliyet = 2.50m },
                new() { Id = 5, Ad = "Karamel Şurubu", Birim = "ml", Stok = 1000m, KritikStok = 250m, BirimMaliyet = 0.45m },
                new() { Id = 6, Ad = "Siyah Çay", Birim = "gr", Stok = 1200m, KritikStok = 250m, BirimMaliyet = 0.55m },
                new() { Id = 7, Ad = "Tereyağlı Kruvasan", Birim = "adet", Stok = 20m, KritikStok = 5m, BirimMaliyet = 48m },
                new() { Id = 8, Ad = "Brownie", Birim = "adet", Stok = 20m, KritikStok = 5m, BirimMaliyet = 45m },
                new() { Id = 9, Ad = "Peynirli Sandviç", Birim = "adet", Stok = 20m, KritikStok = 5m, BirimMaliyet = 44m },
                new() { Id = 10, Ad = "Cookie", Birim = "adet", Stok = 25m, KritikStok = 6m, BirimMaliyet = 38m },
                new() { Id = 11, Ad = "Limonlu Cheesecake", Birim = "adet", Stok = 15m, KritikStok = 4m, BirimMaliyet = 58m }
            };
        }

        public sealed class HammaddeSecenek
        {
            public int Id { get; set; }
            public string Ad { get; set; } = string.Empty;
            public string Birim { get; set; } = "adet";
            public decimal Stok { get; set; }
            public decimal KritikStok { get; set; }
            public decimal BirimMaliyet { get; set; }

            public override string ToString()
            {
                return $"{Ad}  (Mevcut: {Stok.ToString("N2", TrKultur)} {Birim})";
            }
        }

        public sealed class FireSatiri
        {
            public DateTime Tarih { get; set; }
            public int HammaddeId { get; set; }
            public string HammaddeAdi { get; set; } = string.Empty;
            public decimal Miktar { get; set; }
            public string Birim { get; set; } = string.Empty;
            public decimal Maliyet { get; set; }
            public string Aciklama { get; set; } = string.Empty;
        }
    }
}