using Kafe.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kafe.BLL
{
    public class SiparisSonucu
    {
        public bool BasariliMi { get; set; }
        public string Mesaj { get; set; }
        public siparis Siparis { get; set; }
        public odeme Odeme { get; set; }
    }

    public class SiparisManager
    {
        private stokManager _stokManager;
        private UrunManager _urunManager;
        private IPosServisi _posServisi;
        private decimal _kdvOrani;

        public SiparisManager(stokManager stokManager, UrunManager urunManager, IPosServisi posServisi)
        {
            _stokManager = stokManager;
            _urunManager = urunManager;
            _posServisi = posServisi;
            _kdvOrani = 0.10m;
        }

        public siparisKalemi KalemOlustur(urun secilenUrun, int adet, List<hammadde> hammaddeler)
        {
            if (secilenUrun == null || adet <= 0)
            {
                return null;
            }

            decimal birimMaliyet = _urunManager.UrunMaliyetiHesapla(secilenUrun, hammaddeler);

            siparisKalemi kalem = new siparisKalemi();
            kalem.UrunId = secilenUrun.Id;
            kalem.UrunAdi = secilenUrun.Ad;
            kalem.Adet = adet;
            kalem.BirimSatisFiyati = secilenUrun.SatisFiyatı;
            kalem.BirimMaliyet = birimMaliyet;

            return kalem;
        }

        public Dictionary<int, double> GerekenHammaddeleriHesapla(List<siparisKalemi> kalemler, List<urun> urunler)
        {
            Dictionary<int, double> gerekenler = new Dictionary<int, double>();

            if (kalemler == null || urunler == null)
            {
                return gerekenler;
            }

            foreach (siparisKalemi kalem in kalemler)
            {
                if (kalem == null || kalem.Adet <= 0)
                {
                    continue;
                }

                urun secilenUrun = _urunManager.UrunBul(urunler, kalem.UrunId);
                if (secilenUrun == null || secilenUrun.Recete == null)
                {
                    continue;
                }

                foreach (KeyValuePair<int, double> madde in secilenUrun.Recete)
                {
                    if (madde.Value <= 0)
                    {
                        continue;
                    }

                    double toplamIhtiyac = madde.Value * kalem.Adet;

                    if (gerekenler.ContainsKey(madde.Key))
                    {
                        gerekenler[madde.Key] += toplamIhtiyac;
                    }
                    else
                    {
                        gerekenler[madde.Key] = toplamIhtiyac;
                    }
                }
            }

            return gerekenler;
        }

        public SiparisSonucu SiparisTamamla(
            int siparisId,
            List<siparisKalemi> kalemler,
            List<urun> urunler,
            List<hammadde> hammaddeler,
            string odemeYontemi,
            string girilenPin)
        {
            SiparisSonucu sonuc = new SiparisSonucu();
            sonuc.BasariliMi = false;

            if (kalemler == null || kalemler.Count == 0)
            {
                sonuc.Mesaj = "Sepette ürün bulunmuyor.";
                return sonuc;
            }

            if (urunler == null || hammaddeler == null)
            {
                sonuc.Mesaj = "Ürün veya hammadde listesi eksik.";
                return sonuc;
            }

            decimal genelToplam = 0m;
            decimal toplamMaliyet = 0m;

            foreach (siparisKalemi kalem in kalemler)
            {
                if (kalem == null || kalem.Adet <= 0)
                {
                    sonuc.Mesaj = "Geçersiz ürün adedi.";
                    return sonuc;
                }

                urun secilenUrun = _urunManager.UrunBul(urunler, kalem.UrunId);
                if (secilenUrun == null)
                {
                    sonuc.Mesaj = "Ürün bulunamadı: " + kalem.UrunAdi;
                    return sonuc;
                }

                genelToplam += kalem.BirimSatisFiyati * kalem.Adet;
                toplamMaliyet += kalem.BirimMaliyet * kalem.Adet;
            }

            Dictionary<int, double> gerekenler = GerekenHammaddeleriHesapla(kalemler, urunler);

            foreach (KeyValuePair<int, double> giris in gerekenler)
            {
                hammadde malzeme = _urunManager.HammaddeBul(hammaddeler, giris.Key);
                if (malzeme == null)
                {
                    sonuc.Mesaj = "Reçetedeki hammadde bulunamadı (ID: " + giris.Key + ").";
                    return sonuc;
                }

                if (!_stokManager.YeterliStokVarMi(malzeme, giris.Value))
                {
                    sonuc.Mesaj = "Yetersiz stok: " + malzeme.Ad +
                        " (Gereken: " + giris.Value + " " + malzeme.Birim +
                        ", Mevcut: " + malzeme.StokMiktari + " " + malzeme.Birim + ").";
                    return sonuc;
                }
            }

            decimal araToplam = Math.Round(genelToplam / (1m + _kdvOrani), 2);
            decimal kdvTutari = genelToplam - araToplam;

            odeme odeme = _posServisi.OdemeAl(siparisId, genelToplam, odemeYontemi, girilenPin);
            if (odeme == null || !odeme.BasariliMi)
            {
                sonuc.Mesaj = "Ödeme onaylanmadı. Ödeme yöntemini veya kart PIN bilgisini kontrol edin.";
                sonuc.Odeme = odeme;
                return sonuc;
            }

            foreach (KeyValuePair<int, double> giris in gerekenler)
            {
                hammadde malzeme = _urunManager.HammaddeBul(hammaddeler, giris.Key);
                _stokManager.StokDus(malzeme, giris.Value);
            }

            List<siparisKalemi> kopyaKalemler = new List<siparisKalemi>();
            foreach (siparisKalemi kalem in kalemler)
            {
                kalem.SiparisId = siparisId;
                kopyaKalemler.Add(kalem);
            }

            siparis yeniSiparis = new siparis();
            yeniSiparis.Id = siparisId;
            yeniSiparis.Tarih = odeme.IslemTarihi;
            yeniSiparis.AraToplam = araToplam;
            yeniSiparis.KdvTutari = kdvTutari;
            yeniSiparis.GenelToplam = genelToplam;
            yeniSiparis.ToplamMaliyet = toplamMaliyet;
            yeniSiparis.OdemeYontemi = odeme.Yontem;
            yeniSiparis.ProvizyonKodu = odeme.ProvizyonKodu;
            yeniSiparis.Kalemler = kopyaKalemler;

            sonuc.BasariliMi = true;
            sonuc.Mesaj = "Sipariş ve ödeme başarıyla tamamlandı.";
            sonuc.Siparis = yeniSiparis;
            sonuc.Odeme = odeme;

            return sonuc;
        }
    }
}
    

