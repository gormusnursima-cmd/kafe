using MySqlConnector;


namespace Kafe.DAL
{
    // Veritabani baglanti adresini ve test metodunu tutar
    public static class VeritabaniBaglantisi
    {
        public static string BaglantiDizesi =
            "Server=172.21.54.250;Port=30306;Database=db_132530030;Uid=132530030;Pwd=Deneme123!;";

        // MySQL sunucusuna baglanmayi dener, sorun varsa hata firlatir
        public static void BaglantiyiSina()
        {
            using (MySqlConnection baglanti = new MySqlConnection(BaglantiDizesi))
            {
                baglanti.Open();
            }
        }
    }
}