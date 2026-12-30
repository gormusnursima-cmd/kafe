using Kafe.BLL;
using Kafe.Entities;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Kafe.BLL;
using Kafe.Entities;

namespace Kafe.UI
{
    public partial class FireBildirimFormu : Form
    {
        private readonly List<hammadde> _hammaddeler;
        private readonly fireManager _fireManager;
        private readonly stokManager _stokManager;

        private ComboBox cmbHammadde = null!;
        private NumericUpDown numMiktar = null!;
        private Label lblBirim = null!;
        private Label lblMaliyetRozet = null!;
        private TextBox txtAciklama = null!;
        private Label lblMesaj = null!;
        private Button btnKaydet = null!;
        private Button btnKapat = null!;

        public List<fireKaydi> KaydedilenFireler { get; } = new();

        public FireBildirimFormu()
            : this(new List<hammadde>(), new fireManager(new stokManager()), new stokManager())
        {
        }

        public FireBildirimFormu(List<hammadde> hammaddeler, fireManager fireManager, stokManager stokManager)
        {
            InitializeComponent();
            _hammaddeler = hammaddeler ?? new List<hammadde>();
            _stokManager = stokManager ?? new stokManager();
            _fireManager = fireManager ?? new fireManager(_stokManager);
            StartPosition = FormStartPosition.CenterParent;
            Load += FireBildirimFormu_Load;
        }

        private int S(int piksel)
        {
            return (int)(piksel * (DeviceDpi / 96f) + 0.5f);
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
            Text = "Soliva Kafe — Fire Bildirimi";
            ClientSize = new Size(S(560), S(570));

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

            Panel pnlKart = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(S(22), S(94)),
                Size = new Size(S(516), S(454))
            };

            Label lblHammadde = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(24), S(20)),
                Size = new Size(S(468), S(22)),
                Text = "Hammadde Seçimi"
            };

            cmbHammadde = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(S(24), S(45)),
                Size = new Size(S(468), S(32))
            };
            cmbHammadde.SelectedIndexChanged += (_, _) => BirimVeMaliyetiGuncelle();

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
                Maximum = 99999m,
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
                BackColor = Tema.ArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Tema.Karamel,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(S(250), S(112)),
                Size = new Size(S(242), S(38)),
                Text = "Tahmini Maliyet: 0,00 TL",
                TextAlign = ContentAlignment.MiddleCenter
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

            Label lblBilgiNotu = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(24), S(402)),
                Size = new Size(S(468), S(36)),
                Text = "Not: Kaydedilen fireler FireManager üzerinden stoktan düşülür ve yönetici paneline eklenir."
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

        private hammadde? SeciliHammaddeGetir()
        {
            int indeks = cmbHammadde.SelectedIndex;
            if (indeks < 0 || indeks >= _hammaddeler.Count)
            {
                return null;
            }
            return _hammaddeler[indeks];
        }

        private void ListeyiYenile(int seciliIndeks)
        {
            cmbHammadde.Items.Clear();
            foreach (hammadde h in _hammaddeler)
            {
                cmbHammadde.Items.Add($"{h.Ad}  (Mevcut: {h.StokMiktari:N2} {h.Birim})");
            }

            if (_hammaddeler.Count > 0)
            {
                if (seciliIndeks < 0)
                {
                    seciliIndeks = 0;
                }
                if (seciliIndeks >= _hammaddeler.Count)
                {
                    seciliIndeks = _hammaddeler.Count - 1;
                }
                cmbHammadde.SelectedIndex = seciliIndeks;
            }

            BirimVeMaliyetiGuncelle();
        }

        private void BirimVeMaliyetiGuncelle()
        {
            hammadde? secili = SeciliHammaddeGetir();
            if (secili != null)
            {
                lblBirim.Text = secili.Birim;
            }
            else
            {
                lblBirim.Text = "";
            }
            MaliyetiGuncelle();
        }

        private void MaliyetiGuncelle()
        {
            hammadde? secili = SeciliHammaddeGetir();
            if (secili != null)
            {
                decimal tutar = _fireManager.FireZarariHesapla(secili, (double)numMiktar.Value);
                lblMaliyetRozet.Text = $"Tahmini Maliyet: {tutar:N2} TL";
            }
            else
            {
                lblMaliyetRozet.Text = "Tahmini Maliyet: 0,00 TL";
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            hammadde? secili = SeciliHammaddeGetir();
            if (secili == null)
            {
                MesajGoster("Lütfen listeden bir hammadde seçin.", false);
                return;
            }

            double miktar = (double)numMiktar.Value;
            if (miktar <= 0)
            {
                MesajGoster("Fire miktarı 0'dan büyük olmalıdır.", false);
                return;
            }

            if (!_stokManager.YeterliStokVarMi(secili, miktar))
            {
                MesajGoster($"Yetersiz stok! Mevcut miktar: {secili.StokMiktari:N2} {secili.Birim}.", false);
                return;
            }

            string aciklama = txtAciklama.Text.Trim();
            if (aciklama == "")
            {
                MesajGoster("Lütfen fire sebebini / açıklamasını yazın.", false);
                txtAciklama.Focus();
                return;
            }

            int seciliIndeks = cmbHammadde.SelectedIndex;
            fireKaydi kayit = _fireManager.FireBildir(secili, miktar, aciklama);
            if (kayit == null)
            {
                MesajGoster("Fire kaydedilemedi. Stok ve miktar bilgisini kontrol edin.", false);
                return;
            }

            KaydedilenFireler.Add(kayit);
            ListeyiYenile(seciliIndeks);
            txtAciklama.Clear();
            numMiktar.Value = 1m;
            MesajGoster($"Fire kaydedildi: {kayit.Miktar:N2} {kayit.Birim} {kayit.HammaddeAdi} ({kayit.MaliyetZarari:N2} TL).", true);
        }

        private void MesajGoster(string metin, bool basarili)
        {
            lblMesaj.ForeColor = basarili ? Tema.BasariYesili : Tema.KirmiziUyari;
            lblMesaj.Text = metin;
        }

        private void FireBildirimFormu_Load_1(object sender, EventArgs e)
        {

        }
    }
}