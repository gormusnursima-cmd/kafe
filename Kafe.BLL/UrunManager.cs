using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public class UrunManager
    {
        private stokManager _stokManager;

        public UrunManager(stokManager stokManager)
        {
            _stokManager = stokManager;
        }

        public decimal IkiBasamagaYuvarla(decimal sayi)
        {
            if (sayi >= 0m)
            {
                int kurus = (int)(sayi * 100m + 0.5m);
                return kurus / 100m;
            }
            else
            {
                int kurus = (int)(sayi * 100m - 0.5m);
                return kurus / 100m;
            }
        }

        private ReceteKalemi ReceteKalemiBul(urun secilenUrun, int hammaddeId)
        {
            foreach (ReceteKalemi madde in secilenUrun.Recete)
            {
                if (madde.HammaddeId == hammaddeId)
                {
                    return madde;
                }
            }

            return null;
        }

        public bool ReceteyeHammaddeEkle(urun secilenUrun, int hammaddeId, double miktar)
        {
            if (secilenUrun == null || hammaddeId <= 0 || miktar <= 0)
            {
                return false;
            }

            ReceteKalemi mevcut = ReceteKalemiBul(secilenUrun, hammaddeId);
            if (mevcut != null)
            {
                mevcut.Miktar = miktar;
            }
            else
            {
                secilenUrun.Recete.Add(new ReceteKalemi(hammaddeId, miktar));
            }

            return true;
        }

        public bool RecetedenHammaddeSil(urun secilenUrun, int hammaddeId)
        {
            if (secilenUrun == null)
            {
                return false;
            }

            ReceteKalemi mevcut = ReceteKalemiBul(secilenUrun, hammaddeId);
            if (mevcut == null)
            {
                return false;
            }

            secilenUrun.Recete.Remove(mevcut);
            return true;
        }

        public hammadde HammaddeBul(List<hammadde> hammaddeler, int hammaddeId)
        {
            if (hammaddeler == null)
            {
                return null;
            }

            foreach (hammadde h in hammaddeler)
            {
                if (h != null && h.Id == hammaddeId)
                {
                    return h;
                }
            }

            return null;
        }

        public urun UrunBul(List<urun> urunler, int urunId)
        {
            if (urunler == null)
            {
                return null;
            }

            foreach (urun u in urunler)
            {
                if (u != null && u.Id == urunId)
                {
                    return u;
                }
            }

            return null;
        }

        public decimal UrunMaliyetiHesapla(urun secilenUrun, List<hammadde> hammaddeler)
        {
            decimal toplamMaliyet = 0m;

            if (secilenUrun == null || hammaddeler == null)
            {
                return toplamMaliyet;
            }

            foreach (ReceteKalemi madde in secilenUrun.Recete)
            {
                hammadde h = HammaddeBul(hammaddeler, madde.HammaddeId);
                if (h != null && madde.Miktar > 0)
                {
                    toplamMaliyet += (decimal)madde.Miktar * h.BirimMaliyet;
                }
            }

            return toplamMaliyet;
        }

        public decimal UrunKariHesapla(urun secilenUrun, List<hammadde> hammaddeler, decimal kdvOrani)
        {
            if (secilenUrun == null)
            {
                return 0m;
            }

            if (kdvOrani < 0m)
            {
                kdvOrani = 0m;
            }

            decimal kdvHaricFiyat = IkiBasamagaYuvarla(secilenUrun.SatisFiyatı / (1m + kdvOrani));
            decimal maliyet = UrunMaliyetiHesapla(secilenUrun, hammaddeler);

            return kdvHaricFiyat - maliyet;
        }

        public string UrunIcerikOzetiGetir(urun secilenUrun, List<hammadde> hammaddeler)
        {
            if (secilenUrun == null)
            {
                return "";
            }

            string ozet = secilenUrun.UrunDetayiGetir();

            if (secilenUrun.Recete.Count == 0 || hammaddeler == null)
            {
                return ozet + "\nİçerik bilgisi tanımlanmamış.";
            }

            ozet += "\nİçindekiler:";

            foreach (ReceteKalemi madde in secilenUrun.Recete)
            {
                hammadde h = HammaddeBul(hammaddeler, madde.HammaddeId);
                if (h != null && madde.Miktar > 0)
                {
                    ozet += "\n- " + h.Ad + ": " + madde.Miktar + " " + h.Birim;
                }
            }

            return ozet;
        }

        public bool UrunSatilabilirMi(urun secilenUrun, int adet, List<hammadde> hammaddeler)
        {
            if (secilenUrun == null || adet <= 0 || hammaddeler == null)
            {
                return false;
            }
            foreach (ReceteKalemi madde in secilenUrun.Recete)
            {
                hammadde h = HammaddeBul(hammaddeler, madde.HammaddeId);
                if (h == null)
                {
                    return false;
                }
                if (madde.Miktar > 0 && !_stokManager.YeterliStokVarMi(h, madde.Miktar * adet))
                {
                    return false;
                }
            }
            return true;
        }
    }
}


