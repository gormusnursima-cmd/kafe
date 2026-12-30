using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Kafe.Entities;

namespace Kafe.DAL
{
    public class KafeVericontext
    {
        public static List<hammadde> Hammeddeler { get; set; }
        public static List<urun> Urunler { get; set; }
        public static List<kullanici> Kullanicilar { get; set; }

        static KafeVericontext()
        {
            Hammeddeler = new List<hammadde>
            {
                new hammadde(1, "Espresso Çekirdeği", "gram", 10000, 0.85m),
                new hammadde(2, "Tam Yağlı Süt", "ml", 48000, 0.04m),
                new hammadde(3, "Karamel Şurubu", "ml", 6000, 0.35m),
                new hammadde(4, "Matcha Tozu", "gram", 200, 1.8m),
                new hammadde(5, "Filtre Kahve Tozu", "gram", 3000, 0.9m),
                new hammadde(6, "Çay Poşeti", "adet", 300, 0.24m),
                new hammadde(7, "Kruvasan Hamuru", "adet", 100, 50m),
                new hammadde(8, "Glutensiz Brownie Hamuru", "adet", 30, 35m),
                new hammadde(9, "Peynirli Sandviç Hamuru", "adet", 40, 25m),
                new hammadde(10, "Cookie Hamuru", "adet", 100, 50m),
                new hammadde(11, "Limonlu Cheesecake Hamuru", "adet", 30, 45m),
                new hammadde(12, "Waffle Hamuru", "adet", 50, 60m),
                new hammadde(13,"Su","ml",50000,0.01m),
                new hammadde(14,"Buz","gram",15000,0.01m)
            };
            Urunler = new List<urun>();
            var latteKucuk = new icecek(1, "Caffe Latte", 115m, "Küçük", true);
            latteKucuk.Recete.Add(new ReceteKalemi(1, 18));
            latteKucuk.Recete.Add(new ReceteKalemi(2, 150));
            Urunler.Add(latteKucuk);

            var latteOrta = new icecek(2, "Caffe Latte", 135m, "Orta", true);
            latteOrta.Recete.Add(new ReceteKalemi(1, 18));
            latteOrta.Recete.Add(new ReceteKalemi(2, 240));
            Urunler.Add(latteOrta);
            var latteBuyuk = new icecek(3, "Caffe Latte", 160m, "Büyük", true);
            latteBuyuk.Recete.Add(new ReceteKalemi(1, 27));
            latteBuyuk.Recete.Add(new ReceteKalemi(2, 320));
            Urunler.Add(latteBuyuk);
            var LatteKucuk = new icecek(4, "İce Caffe Latte", 115m, "Küçük", false);
            LatteKucuk.Recete.Add(new ReceteKalemi(1, 18));
            LatteKucuk.Recete.Add(new ReceteKalemi(2, 130));
            LatteKucuk.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(LatteKucuk);
            var LatteOrta = new icecek(5, "İce Caffe Latte", 135m, "Orta", false);
            LatteOrta.Recete.Add(new ReceteKalemi(1, 18));
            LatteOrta.Recete.Add(new ReceteKalemi(2, 200));
            LatteOrta.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(LatteOrta);
            var LatteBuyuk = new icecek(6, "İce Caffe Latte", 160m, "Büyük", false);
            LatteBuyuk.Recete.Add(new ReceteKalemi(1, 27));
            LatteBuyuk.Recete.Add(new ReceteKalemi(2, 270));
            LatteBuyuk.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(LatteBuyuk);
            var filtrekahveKucuk = new icecek(7, "Filtre Kahve", 95m, "Küçük", true);
            filtrekahveKucuk.Recete.Add(new ReceteKalemi(5, 15));
            filtrekahveKucuk.Recete.Add(new ReceteKalemi(13, 240));
            Urunler.Add(filtrekahveKucuk);
            var filtrekahveOrta = new icecek(8, "Filtre Kahve", 115m, "Orta", true);
            filtrekahveOrta.Recete.Add(new ReceteKalemi(5, 22));
            filtrekahveOrta.Recete.Add(new ReceteKalemi(13, 350));
            Urunler.Add(filtrekahveOrta);
            var filtrekahveBuyuk = new icecek(9, "Filtre Kahve", 135m, "Büyük", true);
            filtrekahveBuyuk.Recete.Add(new ReceteKalemi(5, 29));
            filtrekahveBuyuk.Recete.Add(new ReceteKalemi(13, 460));
            Urunler.Add(filtrekahveBuyuk);
            var americanoKucuk = new icecek(10, "İce Americano", 95m, "Küçük", false);
            americanoKucuk.Recete.Add(new ReceteKalemi(1, 18));
            americanoKucuk.Recete.Add(new ReceteKalemi(13, 160));
            americanoKucuk.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(americanoKucuk);
            var americanoOrta = new icecek(11, "İce Americano", 110m, "Orta", false);
            americanoOrta.Recete.Add(new ReceteKalemi(1, 18));
            americanoOrta.Recete.Add(new ReceteKalemi(13, 270));
            americanoOrta.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(americanoOrta);
            var americanoBuyuk = new icecek(12, "İce Americano", 130m, "Büyük", false);
            americanoBuyuk.Recete.Add(new ReceteKalemi(1, 27));
            americanoBuyuk.Recete.Add(new ReceteKalemi(13, 350));
            americanoBuyuk.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(americanoBuyuk);
            var Matcha = new icecek(13, "Matcha", 135m, "Orta", false);
            Matcha.Recete.Add(new ReceteKalemi(4, 3));
            Matcha.Recete.Add(new ReceteKalemi(13, 75));
            Matcha.Recete.Add(new ReceteKalemi(2, 200));
            Matcha.Recete.Add(new ReceteKalemi(14, 120));
            Urunler.Add(Matcha);
            var caramelMacchiato = new icecek(14, "Karamel Macchiato", 155m, "Orta", false);
            caramelMacchiato.Recete.Add(new ReceteKalemi(1, 18));
            caramelMacchiato.Recete.Add(new ReceteKalemi(14, 120));
            caramelMacchiato.Recete.Add(new ReceteKalemi(2, 225));
            caramelMacchiato.Recete.Add(new ReceteKalemi(3, 20));
            Urunler.Add(caramelMacchiato);
            var cayKucuk = new icecek(15, "Çay", 40m, "Küçük", true);
            cayKucuk.Recete.Add(new ReceteKalemi(6, 1));
            cayKucuk.Recete.Add(new ReceteKalemi(13, 220));
            Urunler.Add(cayKucuk);
            var cayOrta = new icecek(16, "Çay", 55m, "Orta", true);
            cayOrta.Recete.Add(new ReceteKalemi(6, 1));
            cayOrta.Recete.Add(new ReceteKalemi(13, 320));
            Urunler.Add(cayOrta);
            var caybuyuk = new icecek(17, "Çay", 70m, "Büyük", true);
            caybuyuk.Recete.Add(new ReceteKalemi(6, 2));
            caybuyuk.Recete.Add(new ReceteKalemi(13, 420));
            Urunler.Add(caybuyuk);
            var kruvasan = new Yiyecek(18, "Tereyağlı Kruvasan", 125m, 340, false);
            kruvasan.Recete.Add(new ReceteKalemi(7, 1));
            Urunler.Add(kruvasan);
            var brownie = new Yiyecek(19, "Brownie", 115m, 410, true);
            brownie.Recete.Add(new ReceteKalemi(8, 1));
            Urunler.Add(brownie);
            var sandvic = new Yiyecek(20, "Peynirli Sandviç", 110m, 380, false);
            sandvic.Recete.Add(new ReceteKalemi(9, 1));
            Urunler.Add(sandvic);
            var cookie = new Yiyecek(21, "Cookie", 115m, 320, false);
            cookie.Recete.Add(new ReceteKalemi(10, 1));
            Urunler.Add(cookie);
            var cheesecake = new Yiyecek(22, "Limonlu Cheesecake", 145m, 390, false);
            cheesecake.Recete.Add(new ReceteKalemi(11, 1));
            Urunler.Add(cheesecake);
            var waffle = new Yiyecek(23, "Waffle", 180m, 550, false);
            waffle.Recete.Add(new ReceteKalemi(12, 1));
            Urunler.Add(waffle);

            Kullanicilar = new List<kullanici>
            {
                new kullanici(1, "yönetici","1234","Yonetici")
            };

        }
    }
}
