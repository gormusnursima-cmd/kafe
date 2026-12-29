using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public class fireManager
    {
        private stokManager _stokManager;

        public fireManager(stokManager stokManager)
        {
            _stokManager = stokManager;
        }

        public decimal FireZarariHesapla(hammadde malzeme, double miktar)
        {
            if (malzeme == null || miktar <= 0)
            {
                return 0m;
            }

            return (decimal)miktar * malzeme.BirimMaliyet;
        }

        public fireKaydi FireBildir(hammadde malzeme, double miktar, string sebep)
        {
            if (malzeme == null || miktar <= 0)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(sebep))
            {
                sebep = "Belirtilmedi";
            }

            bool stokDustu = _stokManager.StokDus(malzeme, miktar);
            if (!stokDustu)
            {
                return null;
            }

            decimal zarar = FireZarariHesapla(malzeme, miktar);

            fireKaydi kayit = new fireKaydi();
            kayit.HammaddeId = malzeme.Id;
            kayit.HammaddeAdi = malzeme.Ad;
            kayit.Miktar = miktar;
            kayit.Birim = malzeme.Birim;
            kayit.Sebep = sebep.Trim();
            kayit.MaliyetZarari = zarar;
            kayit.Tarih = DateTime.Now;

            return kayit;
        }

        public decimal ToplamFireZarariHesapla(List<fireKaydi> fireler)
        {
            decimal toplam = 0m;

            if (fireler == null)
            {
                return toplam;
            }

            foreach (fireKaydi kayit in fireler)
            {
                toplam += kayit.MaliyetZarari;
            }

            return toplam;
        }
    }
}
