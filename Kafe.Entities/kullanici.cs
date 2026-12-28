using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class kullanici
    {
        public int Id { get; set; }
        public string ad { get; set; } = "";
        public string Pin { get; set; } = "";
        public string Rol { get; set; } = "";// "Yönetici" veya"Çalışan"
        public kullanici (int id,string Ad,string pin,string rol)
        {
            Id = id;
            ad = Ad;
            Pin = pin;
            Rol = rol;
        }
    }
}
