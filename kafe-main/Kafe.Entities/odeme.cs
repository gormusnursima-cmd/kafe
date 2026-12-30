using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class odeme
    {
        public int Id { get; set; }
        public int SiparisId { get; set; }
        public decimal Tutar { get; set; }
        public string Yontem { get; set; } = ""; // "Nakit", "Temassiz" veya "KartPIN"
        public string ProvizyonKodu { get; set; } = "";
        public bool BasariliMi { get; set; }
        public DateTime IslemTarihi { get; set; } = DateTime.Now;
    }
}
