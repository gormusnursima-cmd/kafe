using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public class KullaniciManager
    {
        public kullanici GirisYap(List<kullanici> kullanicilar, string pin)
        {
            if (kullanicilar == null || string.IsNullOrWhiteSpace(pin))
            {
                return null;
            }

            string temizPin = pin.Trim();

            foreach (kullanici kullanici in kullanicilar)
            {
                if (kullanici.Pin == temizPin)
                {
                    return kullanici;
                }
            }

            return null;
        }

        public bool YoneticiMi(kullanici kullanici)
        {
            if (kullanici == null)
            {
                return false;
            }

            return kullanici.Rol == "Yonetici";
        }
    }

}

