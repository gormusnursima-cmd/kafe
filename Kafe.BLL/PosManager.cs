using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public class PosManager : IPosServisi
    {
        private int _sayac = 100000;
        public odeme OdemeAl(int siparisId, decimal tutar, string yontem, string girilenPin)
        {
            odeme odeme = new odeme();
            odeme.SiparisId = siparisId;
            odeme.Tutar = tutar;
            odeme.Yontem = yontem;
            odeme.IslemTarihi = DateTime.Now;
            odeme.BasariliMi = false;
            odeme.ProvizyonKodu = "";

            if (tutar <= 0)
            {
                return odeme;
            }

            if (yontem == "Nakit")
            {
                odeme.BasariliMi = true;
                odeme.ProvizyonKodu = ProvizyonKoduUret("NKT");
                return odeme;
            }

            if (yontem == "Temassiz")
            {
                odeme.BasariliMi = true;
                odeme.ProvizyonKodu = ProvizyonKoduUret("TMS");
                return odeme;
            }

            if (yontem == "KartPIN")
            {
                if (!PinGecerliMi(girilenPin))
                {
                    return odeme;
                }

                odeme.BasariliMi = true;
                odeme.ProvizyonKodu = ProvizyonKoduUret("KRT");
                return odeme;
            }

            return odeme;
        }

        private bool PinGecerliMi(string pin)
        {
            if (string.IsNullOrEmpty(pin) || pin.Length != 4)
            {
                return false;
            }

            foreach (char karakter in pin)
            {
                if (karakter < '0' || karakter > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private string ProvizyonKoduUret(string onEk)
        {
            _sayac++;
            return onEk + "-" + _sayac;
        }
    }
}