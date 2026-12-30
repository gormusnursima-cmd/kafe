using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public class stokManager
    {
        public bool YeterliStokVarMi(hammadde malzeme, double miktar)
        {
            if (malzeme == null || miktar <= 0)
            {
                return false;
            }

            return malzeme.StokMiktari >= miktar;
        }

        public bool StokEkle(hammadde malzeme, double miktar)
        {
            if (malzeme == null || miktar <= 0)
            {
                return false;
            }

            malzeme.StokMiktari += miktar;
            return true;
        }

        public bool StokDus(hammadde malzeme, double miktar)
        {
            if (!YeterliStokVarMi(malzeme, miktar))
            {
                return false;
            }

            malzeme.StokMiktari -= miktar;
            return true;
        }

        public bool KritikStoktaMi(hammadde malzeme, double kritikSinir)
        {
            if (malzeme == null)
            {
                return false;
            }

            return malzeme.StokMiktari <= kritikSinir;
        }

        public List<hammadde> KritikStoktakileriGetir(List<hammadde> hammaddeler, double kritikSinir)
        {
            List<hammadde> kritikListe = new List<hammadde>();

            if (hammaddeler == null)
            {
                return kritikListe;
            }

            foreach (hammadde h in hammaddeler)
            {
                if (h.StokMiktari <= kritikSinir)
                {
                    kritikListe.Add(h);
                }
            }

            return kritikListe;
        }

        public decimal StokDegeriHesapla(hammadde malzeme)
        {
            if (malzeme == null)
            {
                return 0m;
            }

            return (decimal)malzeme.StokMiktari * malzeme.BirimMaliyet;
        }

        public decimal ToplamStokDegeriHesapla(List<hammadde> hammaddeler)
        {
            decimal toplam = 0m;

            if (hammaddeler == null)
            {
                return toplam;
            }

            foreach (hammadde h in hammaddeler)
            {
                toplam += StokDegeriHesapla(h);
            }

            return toplam;
        }
    }
}
    