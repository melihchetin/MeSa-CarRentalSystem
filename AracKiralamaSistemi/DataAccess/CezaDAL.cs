using System;
using System.Data;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class CezaDAL
    {
        public void Ekle(Ceza ceza)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "INSERT INTO TrafikCezalari (AracId, MusteriId, CezaTutari, Tarih, Aciklama, OdendiMi) " +
                            "VALUES (@AracId, @MusteriId, @CezaTutari, @Tarih, @Aciklama, @OdendiMi)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AracId", ceza.AracId);
                    command.Parameters.AddWithValue("@MusteriId", ceza.MusteriId);
                    command.Parameters.AddWithValue("@CezaTutari", ceza.CezaTutari);
                    command.Parameters.AddWithValue("@Tarih", ceza.Tarih);
                    command.Parameters.AddWithValue("@Aciklama", ceza.Aciklama);
                    command.Parameters.AddWithValue("@OdendiMi", ceza.OdendiMi);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void OdemeYap(int id)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE TrafikCezalari SET OdendiMi=1 WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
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
                var query = @"SELECT c.Id, a.Plaka AS Arac, m.AdSoyad AS Musteri, c.CezaTutari, c.Tarih, c.Aciklama, c.OdendiMi
                              FROM TrafikCezalari c
                              INNER JOIN Araclar a ON c.AracId = a.Id
                              INNER JOIN Musteriler m ON c.MusteriId = m.Id
                              ORDER BY c.Id DESC";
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
