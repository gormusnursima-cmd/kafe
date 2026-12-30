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

        public List<ReceteKalemi> GerekenHammaddeleriHesapla(List<siparisKalemi> kalemler, List<urun> urunler, List<hammadde> hammaddeler)
        {
            List<ReceteKalemi> gerekenler = new List<ReceteKalemi>();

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
                if (secilenUrun == null)
                {
                    continue;
                }

                foreach (ReceteKalemi madde in secilenUrun.Recete)
                {
                    if (madde.Miktar <= 0)
                    {
                        continue;
                    }

                    double ihtiyac = madde.Miktar * kalem.Adet;
                    bool bulundu = false;

                    foreach (ReceteKalemi toplam in gerekenler)
                    {
                        if (toplam.HammaddeId == madde.HammaddeId)
                        {
                            toplam.Miktar += ihtiyac;
                            bulundu = true;
                            break;
                        }
                    }

                    if (!bulundu)
                    {
                        gerekenler.Add(new ReceteKalemi(madde.HammaddeId, ihtiyac));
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

            List<ReceteKalemi> gerekenler = GerekenHammaddeleriHesapla(kalemler, urunler,hammaddeler);

            foreach (ReceteKalemi giris in gerekenler)
            {
                hammadde malzeme = _urunManager.HammaddeBul(hammaddeler, giris.HammaddeId);
                if (malzeme == null)
                {
                    sonuc.Mesaj = "Reçetedeki hammadde bulunamadı (ID: " + giris.HammaddeId + ").";
                    return sonuc;
                }

                if (!_stokManager.YeterliStokVarMi(malzeme, giris.Miktar))
                {
                    sonuc.Mesaj = "Yetersiz stok: " + malzeme.Ad +
                        " (Gereken: " + giris.Miktar + " " + malzeme.Birim +
                        ", Mevcut: " + malzeme.StokMiktari + " " + malzeme.Birim + ").";
                    return sonuc;
                }
            }

            decimal araToplam = _urunManager.IkiBasamagaYuvarla(genelToplam / (1m + _kdvOrani));
            decimal kdvTutari = genelToplam - araToplam;

            odeme odeme = _posServisi.OdemeAl(siparisId, genelToplam, odemeYontemi, girilenPin);
            if (odeme == null || !odeme.BasariliMi)
            {
                sonuc.Mesaj = "Ödeme onaylanmadı. Ödeme yöntemini veya kart PIN bilgisini kontrol edin.";
                sonuc.Odeme = odeme;
                return sonuc;
            }

            foreach (ReceteKalemi giris in gerekenler)
            {
                hammadde malzeme = _urunManager.HammaddeBul(hammaddeler, giris.HammaddeId);
                _stokManager.StokDus(malzeme, giris.Miktar);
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
