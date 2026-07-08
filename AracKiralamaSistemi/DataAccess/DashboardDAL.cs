using System;
using MySql.Data.MySqlClient;

namespace AracKiralamaSistemi.DataAccess
{
    public class DashboardDAL
    {
        public int GetToplamAracSayisi() => GetCount("SELECT COUNT(*) FROM Araclar");
        public int GetMusaitAracSayisi() => GetCount("SELECT COUNT(*) FROM Araclar WHERE Durum='Müsait'");
        public int GetKiradakiAracSayisi() => GetCount("SELECT COUNT(*) FROM Araclar WHERE Durum='Kirada'");
        public int GetBakimdakiAracSayisi() => GetCount("SELECT COUNT(*) FROM Araclar WHERE Durum='Bakımda'");
        public int GetAktifKiralamaSayisi() => GetCount("SELECT COUNT(*) FROM Kiralamalar WHERE Durum='Aktif'");
        public int GetGunlukKiralamaSayisi() => GetCount($"SELECT COUNT(*) FROM Kiralamalar WHERE DATE(BaslangicTarihi) = '{DateTime.Today:yyyy-MM-dd}'");
        
        public decimal GetGunlukGelir()
        {
            decimal gelir = 0;
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = $"SELECT SUM(Tutar) FROM Odemeler WHERE DATE(OdemeTarihi) = '{DateTime.Today:yyyy-MM-dd}'";
                using (var command = new MySqlCommand(query, connection))
                {
                    connection.Open();
                    var result = command.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        gelir = Convert.ToDecimal(result);
                    }
                }
            }
            return gelir;
        }

        private int GetCount(string query)
        {
            int count = 0;
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                using (var command = new MySqlCommand(query, connection))
                {
                    connection.Open();
                    count = Convert.ToInt32(command.ExecuteScalar());
                }
            }
            return count;
        }
    }
}
