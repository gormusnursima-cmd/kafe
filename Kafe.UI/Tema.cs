using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Kafe.UI
{
    // Projenin tüm renk kodları bu dosyada toplanmıştır.
    // Bir rengi değiştirmek için yalnızca buradaki RGB değerini güncellemek yeterlidir.
    public static class Tema
    {
        public static readonly Color UstBar = Color.FromArgb(22, 34, 49);          // #162231
        public static readonly Color KategoriBar = Color.FromArgb(33, 47, 66);     // #212F42
        public static readonly Color ArkaPlan = Color.FromArgb(238, 242, 246);     // #EEF2F6
        public static readonly Color KartArkaPlan = Color.White;                   // #FFFFFF
        public static readonly Color KartKenarlik = Color.FromArgb(214, 224, 234); // #D6E0EA
        public static readonly Color SepetPanel = Color.FromArgb(21, 34, 50);      // #152232
        public static readonly Color SepetCizgi = Color.FromArgb(232, 238, 243);   // #E8EEF3

        public static readonly Color Karamel = Color.FromArgb(200, 131, 61);       // #C8833D
        public static readonly Color KaramelHover = Color.FromArgb(178, 112, 48);  // #B27030

        public static readonly Color KoyuButon = Color.FromArgb(40, 58, 80);       // #283A50
        public static readonly Color KoyuButonHover = Color.FromArgb(52, 74, 100); // #344A64
        public static readonly Color KoyuSekme = Color.FromArgb(42, 59, 81);       // #2A3B51
        public static readonly Color KoyuRozet = Color.FromArgb(35, 50, 69);       // #233245
        public static readonly Color KoyuKenarlik = Color.FromArgb(62, 79, 101);   // #3E4F65
        public static readonly Color AltKoyuButon = Color.FromArgb(28, 42, 59);    // #1C2A3B

        public static readonly Color YaziKoyu = Color.FromArgb(27, 39, 53);        // #1B2735
        public static readonly Color YaziSoluk = Color.FromArgb(107, 122, 140);    // #6B7A8C
        public static readonly Color YaziAcik = Color.White;
        public static readonly Color YaziAcikSoluk = Color.FromArgb(196, 208, 220);// #C4D0DC

        public static readonly Color KirmiziUyari = Color.FromArgb(224, 98, 98);   // #E06262
        public static readonly Color FisKenarlik = Color.FromArgb(92, 112, 136);   // #5C7088

        public static GraphicsPath YuvarlatilmisYol(Rectangle alan, int yaricap)
        {
            GraphicsPath yol = new();
            if (alan.Width <= 0 || alan.Height <= 0)
            {
                return yol;
            }

            int cap = Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height));
            if (cap <= 0)
            {
                yol.AddRectangle(alan);
                return yol;
            }

            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static void KoseYuvarlat(Control kontrol, int yaricap)
        {
            void Guncelle()
            {
                if (kontrol.Width <= 0 || kontrol.Height <= 0)
                {
                    return;
                }

                using GraphicsPath yol = YuvarlatilmisYol(new Rectangle(0, 0, kontrol.Width, kontrol.Height), yaricap);
                Region? eskiBolge = kontrol.Region;
                kontrol.Region = new Region(yol);
                eskiBolge?.Dispose();
            }

            Guncelle();
            kontrol.Resize += (_, _) => Guncelle();
        }

        public static void YuvarlatilmisKutuCiz(Graphics g, Rectangle alan, Color dolgu, Color? kenarlik, int yaricap, int kalinlik = 1)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle cizimAlani = new(alan.X, alan.Y, alan.Width - 1, alan.Height - 1);
            using GraphicsPath yol = YuvarlatilmisYol(cizimAlani, yaricap);
            using SolidBrush firca = new(dolgu);
            g.FillPath(firca, yol);

            if (kenarlik.HasValue && kalinlik > 0)
            {
                using Pen kalem = new(kenarlik.Value, kalinlik);
                g.DrawPath(kalem, yol);
            }
        }
    }
}