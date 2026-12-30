using System.Collections.Generic;
using Kafe.DAL.Interfaces;
using Kafe.Entities;
using MySqlConnector;
namespace Kafe.DAL.Repositories
{
    public class MySqlHammaddeRepository : IHammaddeRepository
    {
        private readonly string _baglantiDizesi;

        // Baglanti dizesi disaridan (BLL veya ayar sinifindan) verilir
        public MySqlHammaddeRepository(string baglantiDizesi)
        {
            _baglantiDizesi = baglantiDizesi;
        }

        // Tum hammaddeleri veritabanindan okuyup List<hammadde> olarak doner
        public List<hammadde> TumunuGetir()
        {
            List<hammadde> liste = new List<hammadde>();

            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = "SELECT id, ad, birim, stok_miktari, birim_maliyet FROM hammaddeler ORDER BY id;";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                using (MySqlDataReader okuyucu = komut.ExecuteReader())
                {
                    // Her satiri hammadde nesnesine donusturup listeye ekleriz
                    while (okuyucu.Read())
                    {
                        hammadde item = new hammadde(
                            okuyucu.GetInt32(0),     // id
                            okuyucu.GetString(1),    // ad
                            okuyucu.GetString(2),    // birim
                            okuyucu.GetDouble(3),    // stok_miktari
                            okuyucu.GetDecimal(4)    // birim_maliyet
                        );
                        liste.Add(item);
                    }
                }
            }

            return liste;
        }

        // Belirli bir ID'ye sahip hammaddeyi getirir; bulamazsa null doner
        public hammadde IdIleGetir(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = "SELECT id, ad, birim, stok_miktari, birim_maliyet FROM hammaddeler WHERE id = @id;";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            return new hammadde(
                                okuyucu.GetInt32(0),
                                okuyucu.GetString(1),
                                okuyucu.GetString(2),
                                okuyucu.GetDouble(3),
                                okuyucu.GetDecimal(4)
                            );
                        }
                    }
                }
            }

            return null;
        }

        // Yeni hammadde ekler; ayni ad zaten varsa (1062) false doner
        public bool Ekle(hammadde yeniHammadde)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = @"INSERT INTO hammaddeler (ad, birim, stok_miktari, birim_maliyet)
                                     VALUES (@ad, @birim, @stok, @maliyet);";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", yeniHammadde.Ad);
                    komut.Parameters.AddWithValue("@birim", yeniHammadde.Birim);
                    komut.Parameters.AddWithValue("@stok", yeniHammadde.StokMiktari);
                    komut.Parameters.AddWithValue("@maliyet", yeniHammadde.BirimMaliyet);

                    try
                    {
                        return komut.ExecuteNonQuery() == 1;
                    }
                    catch (MySqlException ex) when (ex.Number == 1062)
                    {
                        // Ayni hammadde adi zaten kayitli
                        return false;
                    }
                }
            }
        }

        // Stok dusumu veya eklemesi sonrasi guncel stogu veritabanina yazar
        public bool StokGuncelle(int id, double yeniStok)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = "UPDATE hammaddeler SET stok_miktari = @stok WHERE id = @id;";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@stok", yeniStok);
                    komut.Parameters.AddWithValue("@id", id);

                    return komut.ExecuteNonQuery() == 1;
                }
            }
        }

        // ID'ye gore hammadde siler
        public bool Sil(int id)
        {
            using (MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi))
            {
                baglanti.Open();
                const string sql = "DELETE FROM hammaddeler WHERE id = @id;";

                using (MySqlCommand komut = new MySqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", id);
                    return komut.ExecuteNonQuery() == 1;
                }
            }
        }
    }
}