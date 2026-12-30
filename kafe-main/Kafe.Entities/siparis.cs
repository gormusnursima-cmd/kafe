using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class siparis
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public decimal AraToplam { get; set; }
        public decimal KdvTutari { get; set; }
        public decimal GenelToplam { get; set; }
        public decimal ToplamMaliyet { get; set; }
        public string OdemeYontemi { get; set; } = ""; // "Nakit", "Temassiz" veya "KartPIN"
        public string ProvizyonKodu { get; set; } = "";
        public List<siparisKalemi> Kalemler { get; set; } = new List<siparisKalemi>();

        public decimal NetKar
        {
            get { return GenelToplam - ToplamMaliyet; }
        }
    }
}
