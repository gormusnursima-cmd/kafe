
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Kafe.Entities
{
    public class Yiyecek : urun
    {
        public int Kalori { get; set; }
        public bool GlutensizMi { get; set; }

        public Yiyecek(int id, string ad, decimal satisFiyati, int kalori, bool glutensizMi)
            : base(id, ad, satisFiyati)
        {
            Kalori = kalori;
            GlutensizMi = glutensizMi;
        }

        public override string UrunDetayiGetir()
        {
            string diyetBilgisi = GlutensizMi ? "Glutensiz" : "Standart";
            return $"{Ad} ({Kalori} kcal, {diyetBilgisi}) - {SatisFiyatı:C2}";
        }
    }
}
