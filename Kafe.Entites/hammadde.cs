using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entites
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
        public hammadde (int id,string ad,string birim, double BaslangiçStok , decimal birimMaliyet)
        {
            Id = id;
            Ad = ad;
            Birim = birim;
            _stokMiktari = BaslangiçStok >= 0 ? BaslangiçStok : 0;
            BirimMaliyet = birimMaliyet;
        }
        public void StokEkle(double miktar)
        {
            if (miktar <= 0)
                throw new ArgumentException("Eklenecek miktar sıfırdan büyük olmalıdır.");
            _stokMiktari += miktar;

        }
        public void StokDus (double miktar)
        {
            if (miktar <= 0)
                throw new ArgumentException("Düşülecek miktar sıfırdan büyük olmalıdır.");
            if (_stokMiktari < miktar)
                throw new InvalidOperationException($"{Ad} stoğu yetersiz.Mevcut:{_stokMiktari}{Birim},İstenen:{miktar}{Birim}");
            _stokMiktari -= miktar;
        }
    }
}
