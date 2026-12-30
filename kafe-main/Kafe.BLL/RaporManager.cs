using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
   
    
        public class UrunSatisOzeti
        {
            public int UrunId { get; set; }
            public string UrunAdi { get; set; }
            public int ToplamAdet { get; set; }
            public decimal ToplamSatis { get; set; }
            public decimal ToplamKar { get; set; }
        }

        public class RaporManager
        {
            public decimal ToplamCiroHesapla(List<siparis> siparisler)
            {
                decimal toplam = 0m;

                if (siparisler == null)
                {
                    return toplam;
                }

                foreach (siparis siparis in siparisler)
                {
                    toplam += siparis.GenelToplam;
                }

                return toplam;
            }

            public decimal KdvHaricCiroHesapla(List<siparis> siparisler)
            {
                decimal toplam = 0m;

                if (siparisler == null)
                {
                    return toplam;
                }

                foreach (siparis siparis in siparisler)
                {
                    toplam += siparis.AraToplam;
                }

                return toplam;
            }

            public decimal ToplamMaliyetHesapla(List<siparis> siparisler)
            {
                decimal toplam = 0m;

                if (siparisler == null)
                {
                    return toplam;
                }

                foreach (siparis siparis in siparisler)
                {
                    toplam += siparis.ToplamMaliyet;
                }

                return toplam;
            }

            public decimal NetKarHesapla(List<siparis> siparisler, List<fireKaydi> fireler)
            {
                decimal kdvHaricCiro = KdvHaricCiroHesapla(siparisler);
                decimal urunMaliyeti = ToplamMaliyetHesapla(siparisler);
                decimal fireZarari = 0m;

                if (fireler != null)
                {
                    foreach (fireKaydi fire in fireler)
                    {
                        fireZarari += fire.MaliyetZarari;
                    }
                }

                return kdvHaricCiro - urunMaliyeti - fireZarari;
            }

            public List<siparis> TarihAraliginaGoreSiparisler(List<siparis> siparisler, DateTime baslangic, DateTime bitis)
            {
                List<siparis> filtrelenen = new List<siparis>();

                if (siparisler == null)
                {
                    return filtrelenen;
                }

                foreach (siparis siparis in siparisler)
                {
                    if (siparis.Tarih.Date >= baslangic.Date && siparis.Tarih.Date <= bitis.Date)
                    {
                        filtrelenen.Add(siparis);
                    }
                }

                return filtrelenen;
            }

            public List<UrunSatisOzeti> EnCokSatilanUrunleriGetir(List<siparis> siparisler)
            {
                List<UrunSatisOzeti> sonuc = new List<UrunSatisOzeti>();

                if (siparisler == null)
                {
                    return sonuc;
                }

                foreach (siparis siparis in siparisler)
                {
                    if (siparis.Kalemler == null)
                    {
                        continue;
                    }

                    foreach (siparisKalemi kalem in siparis.Kalemler)
                    {
                        bool bulundu = false;

                        foreach (UrunSatisOzeti ozet in sonuc)
                        {
                            if (ozet.UrunId == kalem.UrunId)
                            {
                                ozet.ToplamAdet += kalem.Adet;
                                ozet.ToplamSatis += kalem.ToplamSatis;
                                ozet.ToplamKar += kalem.NetKar;
                                bulundu = true;
                                break;
                            }
                        }

                        if (!bulundu)
                        {
                            UrunSatisOzeti yeniOzet = new UrunSatisOzeti();
                            yeniOzet.UrunId = kalem.UrunId;
                            yeniOzet.UrunAdi = kalem.UrunAdi;
                            yeniOzet.ToplamAdet = kalem.Adet;
                            yeniOzet.ToplamSatis = kalem.ToplamSatis;
                            yeniOzet.ToplamKar = kalem.NetKar;
                            sonuc.Add(yeniOzet);
                        }
                    }
                }

                for (int i = 0; i < sonuc.Count - 1; i++)
                {
                    for (int j = i + 1; j < sonuc.Count; j++)
                    {
                        if (sonuc[j].ToplamAdet > sonuc[i].ToplamAdet)
                        {
                            UrunSatisOzeti gecici = sonuc[i];
                            sonuc[i] = sonuc[j];
                            sonuc[j] = gecici;
                        }
                    }
                }

                return sonuc;
            }
        }
    }
