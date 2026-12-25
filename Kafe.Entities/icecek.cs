using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class icecek :urun
    {
        public string Boyut { get; set; }
        public bool SıcakMi { get; set; }

        public icecek(int id, string ad, decimal satisFiyatı, string boyut, bool sıcakMi) : base(id, ad, satisFiyatı)
        {
            Boyut = boyut;
            SıcakMi = sıcakMi;
        }
        public override string UrunDetayiGetir()
        {
            string isiDurumu =SıcakMi ?"Sıcak":"Soğuk";
            return $"{Ad}({Boyut}-{isiDurumu})-{SatisFiyatı:C2} ";
        }
    }
}
