using Kafe.BLL;
using Kafe.Entities;
using System.Drawing;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Kafe.BLL;
using Kafe.Entities;

namespace Kafe.UI
{
    public partial class YoneticiGirisFormu : Form
    {
        private readonly List<kullanici> _kullanicilar;
        private readonly KullaniciManager _kullaniciManager;

        private TextBox txtPin = null!;
        private Label lblUyari = null!;

        public bool GirisBasarili { get; private set; }
        public kullanici? GirisYapanKullanici { get; private set; }

        public YoneticiGirisFormu() : this(new List<kullanici>(), new KullaniciManager())
        {
        }

        public YoneticiGirisFormu(List<kullanici> kullanicilar, KullaniciManager kullaniciManager)
        {
            InitializeComponent();
            _kullanicilar = kullanicilar ?? new List<kullanici>();
            _kullaniciManager = kullaniciManager ?? new KullaniciManager();
            StartPosition = FormStartPosition.CenterParent;
            Load += YoneticiGirisFormu_Load;
        }

        private int S(int piksel)
        {
            return (int)(piksel * (DeviceDpi / 96f) + 0.5f);
        }

        private void YoneticiGirisFormu_Load(object? sender, EventArgs e)
        {
            TasarimiOlustur();
            if (Owner != null)
            {
                CenterToParent();
            }
            else
            {
                CenterToScreen();
            }
            txtPin.Focus();
        }

        private void TasarimiOlustur()
        {
            Controls.Clear();
            BackColor = Tema.ArkaPlan;
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Text = "Soliva Kafe — Yönetici Girişi";
            ClientSize = new Size(S(400), S(290));

            Panel pnlUst = new()
            {
                BackColor = Tema.UstBar,
                Dock = DockStyle.Top,
                Height = S(64)
            };

            Label lblBaslik = new()
            {
                ForeColor = Tema.YaziAcik,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                Location = new Point(S(20), S(11)),
                Size = new Size(S(360), S(24)),
                Text = "Yönetici Girişi"
            };

            Label lblAltBaslik = new()
            {
                ForeColor = Tema.YaziAcikSoluk,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(S(20), S(36)),
                Size = new Size(S(360), S(18)),
                Text = "Devam etmek için 4 haneli yönetici PIN kodunu girin."
            };

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);

            Panel pnlKart = new()
            {
                BackColor = Tema.KartArkaPlan,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(S(20), S(82)),
                Size = new Size(S(360), S(188))
            };

            Label lblPinEtiket = new()
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.YaziKoyu,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(S(22), S(18)),
                Size = new Size(S(316), S(22)),
                Text = "Yönetici PIN"
            };

            txtPin = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                Location = new Point(S(22), S(45)),
                MaxLength = 4,
                PasswordChar = '●',
                Size = new Size(S(316), S(36)),
                TextAlign = HorizontalAlignment.Center
            };
            txtPin.KeyPress += (_, e) =>
            {
                if (e.KeyChar != '\b' && (e.KeyChar < '0' || e.KeyChar > '9'))
                {
                    e.Handled = true;
                }
            };

            lblUyari = new Label
            {
                BackColor = Tema.KartArkaPlan,
                ForeColor = Tema.KirmiziUyari,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(S(22), S(88)),
                Size = new Size(S(316), S(24)),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnGiris = new()
            {
                BackColor = Tema.Karamel,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(22), S(122)),
                Size = new Size(S(198), S(42)),
                Text = "GİRİŞ YAP"
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.MouseEnter += (_, _) => btnGiris.BackColor = Tema.KaramelHover;
            btnGiris.MouseLeave += (_, _) => btnGiris.BackColor = Tema.Karamel;
            btnGiris.Click += BtnGiris_Click;

            Button btnIptal = new()
            {
                BackColor = Tema.KoyuButon,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Tema.YaziAcik,
                Location = new Point(S(230), S(122)),
                Size = new Size(S(108), S(42)),
                Text = "İptal"
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.MouseEnter += (_, _) => btnIptal.BackColor = Tema.KoyuButonHover;
            btnIptal.MouseLeave += (_, _) => btnIptal.BackColor = Tema.KoyuButon;

            pnlKart.Controls.Add(lblPinEtiket);
            pnlKart.Controls.Add(txtPin);
            pnlKart.Controls.Add(lblUyari);
            pnlKart.Controls.Add(btnGiris);
            pnlKart.Controls.Add(btnIptal);

            Controls.Add(pnlKart);
            Controls.Add(pnlUst);

            AcceptButton = btnGiris;
            CancelButton = btnIptal;
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            string girilenPin = txtPin.Text.Trim();
            if (girilenPin.Length != 4)
            {
                lblUyari.Text = "Lütfen 4 haneli PIN kodunu girin.";
                txtPin.Focus();
                return;
            }

            kullanici kullanici = _kullaniciManager.GirisYap(_kullanicilar, girilenPin);
            if (kullanici == null)
            {
                lblUyari.Text = "Hatalı PIN! Tekrar deneyin.";
                txtPin.SelectAll();
                txtPin.Focus();
                return;
            }

            if (!_kullaniciManager.YoneticiMi(kullanici))
            {
                lblUyari.Text = "Bu PIN yönetici yetkisine sahip değil.";
                txtPin.SelectAll();
                txtPin.Focus();
                return;
            }

            GirisBasarili = true;
            GirisYapanKullanici = kullanici;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}