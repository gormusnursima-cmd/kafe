using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class fireKaydi
    {
        public int Id { get; set; }
        public int HammaddeId { get; set; }
        public string HammaddeAdi { get; set; } = "";
        public double Miktar { get; set; }
        public string Birim { get; set; } = "";
        public string Sebep { get; set; } = "";
        public decimal MaliyetZarari { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
