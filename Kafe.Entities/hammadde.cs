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
        private double _stokMiktari;
        private double StokMiktari
        {
            get { return _stokMiktari; }
        }
        public hammadde(int id, string ad, string birim, double BaslangiçStok, decimal birimMaliyet)
        {
            Id = id;
            Ad = ad;
            Birim = birim;
            _stokMiktari = BaslangiçStok >= 0 ? BaslangiçStok : 0;
            BirimMaliyet = birimMaliyet;
        }
    }
}
