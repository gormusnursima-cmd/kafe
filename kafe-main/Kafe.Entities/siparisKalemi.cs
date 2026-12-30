using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class siparisKalemi
    {
        public int Id { get; set; }
        public int SiparisId { get; set; }
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = "";
        public int Adet { get; set; }
        public decimal BirimSatisFiyati { get; set; }
        public decimal BirimMaliyet { get; set; }

        public decimal ToplamSatis => Adet * BirimSatisFiyati;
        public decimal ToplamMaliyet => Adet * BirimMaliyet;
        public decimal NetKar => ToplamSatis - ToplamMaliyet;
    }
}
