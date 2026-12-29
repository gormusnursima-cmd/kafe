
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public abstract class urun
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public decimal SatisFiyatı { get; set; }

        public Dictionary< int ,double>Recete { get;set;}
        protected urun(int id, string ad, decimal  satisFiyatı)
        {
            Id = id;
            Ad = ad;
            SatisFiyatı = satisFiyatı>=0? satisFiyatı :0;
            Recete = new Dictionary<int, double>();
        }
        public abstract string UrunDetayiGetir();

    }
}
