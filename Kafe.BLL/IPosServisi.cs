using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public interface IPosServisi
    {
        odeme OdemeAl(int siparisId, decimal tutar, string yontem, string girilenPin);
    }
}
