using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.Entities
{
    public class ReceteKalemi
    {
        public int HammaddeId { get; set; }
        public double Miktar { get; set; }

        public ReceteKalemi(int hammaddeId, double miktar)
        {
            HammaddeId = hammaddeId;
            Miktar = miktar;
        }
    }
}
