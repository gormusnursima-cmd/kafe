using System;
using System.Collections.Generic;
using Kafe.DAL.Interfaces;
using Kafe.Entities;
using MySqlConnector;

namespace Kafe.DAL.Repositories
{
    public class MySqlUrunRepository : IUrunRepository
    {
        private readonly string _baglantiDizesi;

        public MySqlUrunRepository(string baglantiDizesi)
        {
            _baglantiDizesi = baglantiDizesi;
        }

        // Tum urunleri (Icecek ve Yiyecek olarak) receteleriyle birlikte getirir
        public List<urun> TumunuGetir()
        {
            List<urun> urunler = new List<urun>();

            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();

                const string urunSql = @"SELECT id, tur, ad, satis_fiyati, boyut, sicak_mi, kalori, glutensiz_mi
                                         FROM urunler ORDER BY id;";

                using (MySqlCommand komut = new MySqlCommand(urunSql, baglanti))
                using (MySqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        int id = okuyucu.GetInt32(0);
                        string tur = okuyucu.GetString(1);
                        string ad = okuyucu.GetString(2);
                        decimal fiyat = okuyucu.GetDecimal(3);

                        // Veritabanindaki tur bilgisine gore uygun alt sinifi olusturuyoruz
                        if (tur == "Icecek")
                        {
                            string boyut = okuyucu.IsDBNull(4) ? "" : okuyucu.GetString(4);
                            bool sicakMi = !okuyucu.IsDBNull(5) && okuyucu.GetBoolean(5);
                            urunler.Add(new icecek(id, ad, fiyat, boyut, sicakMi));
                        }
                        else if (tur == "Yiyecek")
                        {
                            int kalori = okuyucu.IsDBNull(6) ? 0 : okuyucu.GetInt32(6);
                            bool glutensizMi = !okuyucu.IsDBNull(7) && okuyucu.GetBoolean(7);
                            urunler.Add(new Yiyecek(id, ad, fiyat, kalori, glutensizMi));
                        }
                    }
                }

                // Her urunun recete (hammadde) bilgilerini yukluyoruz
                foreach (urun u in urunler)
                {
                    ReceteyiYukle(baglanti, u);
                }
            }

            return urunler;
        }

        // Yardimci metot: Bir urunun recete kalemlerini Dictionary<int, double> icine doldurur
        private void ReceteyiYukle(MySqlConnection baglanti, urun hedefUrun)
        {
            const string receteSql = "SELECT hammadde_id, miktar FROM urun_receteleri WHERE urun_id = @urunId;";

            using (MySqlCommand komut = new MySqlCommand(receteSql, baglanti))
            {
                komut.Parameters.AddWithValue("@urunId", hedefUrun.Id);

                using (MySqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        int hammaddeId = okuyucu.GetInt32(0);
                        double miktar = okuyucu.GetDouble(1);

                        hedefUrun.Recete[hammaddeId] = new ReceteKalemi(hammaddeId, miktar);
                    }
                }
            }
        }

        // Urunu ve recetesini tek bir transaction icinde kaydeder
        public bool Ekle(urun yeniUrun)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();

                // Urun ve recete birlikte kaydedilsin diye transaction baslatiyoruz
                using (MySqlTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        const string sql = @"INSERT INTO urunler (tur, ad, satis_fiyati, boyut, sicak_mi, kalori, glutensiz_mi)
                                             VALUES (@tur, @ad, @fiyat, @boyut, @sicakMi, @kalori, @glutensizMi);";

                        long eklenenUrunId;

                        using (MySqlCommand komut = new MySqlCommand(sql, baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@ad", yeniUrun.Ad);
                            komut.Parameters.AddWithValue("@fiyat", yeniUrun.SatisFiyatı);

                            if (yeniUrun is icecek ic)
                            {
                                komut.Parameters.AddWithValue("@tur", "Icecek");
                                komut.Parameters.AddWithValue("@boyut", ic.Boyut);
                                komut.Parameters.AddWithValue("@sicakMi", ic.SıcakMi);
                                komut.Parameters.AddWithValue("@kalori", DBNull.Value);
                                komut.Parameters.AddWithValue("@glutensizMi", DBNull.Value);
                            }
                            else if (yeniUrun is Yiyecek yiy)
                            {
                                komut.Parameters.AddWithValue("@tur", "Yiyecek");
                                komut.Parameters.AddWithValue("@boyut", DBNull.Value);
                                komut.Parameters.AddWithValue("@sicakMi", DBNull.Value);
                                komut.Parameters.AddWithValue("@kalori", yiy.Kalori);
                                komut.Parameters.AddWithValue("@glutensizMi", yiy.GlutensizMi);
                            }
                            else
                            {
                                return false;
                            }

                            komut.ExecuteNonQuery();
                            // MySQL'in yeni olusturdugu AUTO_INCREMENT id degerini aliyoruz
                            eklenenUrunId = komut.LastInsertedId;
                        }

                        // Urunun recetesi varsa urun_receteleri tablosuna ekliyoruz
                        if (yeniUrun.Recete != null)
                        {
                            const string receteSql = @"INSERT INTO urun_receteleri (urun_id, hammadde_id, miktar)
                                                       VALUES (@urunId, @hammaddeId, @miktar);";

                            foreach (var kalem in yeniUrun.Recete)
                            {
                                using (MySqlCommand receteKomut = new MySqlCommand(receteSql, baglanti, islem))
                                {
                                    receteKomut.Parameters.AddWithValue("@urunId", eklenenUrunId);
                                    receteKomut.Parameters.AddWithValue("@hammaddeId", kalem.HammaddeId);
                                    receteKomut.Parameters.AddWithValue("@miktar", kalem.Miktar);
                                    receteKomut.ExecuteNonQuery();
                                }
                            }
                        }

                        // Her sey basariliysa veritabanina kalici olarak onayla
                        islem.Commit();
                        return true;
                    }
                    catch (MySqlException ex) when (ex.Number == 1062)
                    {
                        // Ayni urun adi zaten varsa islemi geri al
                        islem.Rollback();
                        return false;
                    }
                    catch
                    {
                        // Beklenmeyen baska bir hatada yarim kayit kalmasin diye geri al
                        islem.Rollback();
                        throw;
                    }
                }
            }
        }

        // Urunun satis fiyatini gunceller
        public bool FiyatGuncelle(int id, decimal yeniFiyat)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = "UPDATE urunler SET satis_fiyati = @fiyat WHERE id = @id;";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@fiyat", yeniFiyat);
                    komut.Parameters.AddWithValue("@id", id);
                    return komut.ExecuteNonQuery() == 1;
                }
            }
        }

        // Urunu siler (ON DELETE CASCADE sayesinde recetesi de otomatik silinir)
        public bool Sil(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = "DELETE FROM urunler WHERE id = @id;";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    return komut.ExecuteNonQuery() == 1;
                }
            }
        }
    }
}