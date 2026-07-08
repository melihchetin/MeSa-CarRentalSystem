using System;
using System.Data;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class OdemeDAL
    {
        public void Ekle(Odeme odeme)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "INSERT INTO Odemeler (KiralamaId, OdemeTarihi, OdemeTipi, Tutar) VALUES (@KiralamaId, @OdemeTarihi, @OdemeTipi, @Tutar)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@KiralamaId", odeme.KiralamaId);
                    command.Parameters.AddWithValue("@OdemeTarihi", odeme.OdemeTarihi);
                    command.Parameters.AddWithValue("@OdemeTipi", odeme.OdemeTipi);
                    command.Parameters.AddWithValue("@Tutar", odeme.Tutar);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public DataTable TumunuGetirDataTable()
        {
            var dt = new DataTable();
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = @"SELECT o.Id, k.KiralamaNo, m.AdSoyad AS Musteri, o.OdemeTarihi, o.OdemeTipi, o.Tutar
                              FROM Odemeler o
                              INNER JOIN Kiralamalar k ON o.KiralamaId = k.Id
                              INNER JOIN Musteriler m ON k.MusteriId = m.Id
                              ORDER BY o.Id DESC";
                using (var command = new MySqlCommand(query, connection))
                {
                    using (var adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}
