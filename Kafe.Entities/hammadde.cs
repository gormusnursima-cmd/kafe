using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class hammadde
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Birim { get; set; }
        public decimal BirimMaliyet { get; set; }
        public double StokMiktari { get; set; }

        public hammadde(int id, string ad, string birim, double baslangicStok, decimal birimMaliyet)
        {
            Id = id;
            Ad = ad;
            Birim = birim;
            StokMiktari = baslangicStok >= 0 ? baslangicStok : 0;
            BirimMaliyet = birimMaliyet;
        }
    }
}
