using System;
using System.Data;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class BakimDAL
    {
        public void Ekle(Bakim bakim)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "INSERT INTO BakimKayitlari (AracId, BakimTipi, BaslangicTarihi, BitisTarihi, Maliyet, Aciklama) " +
                            "VALUES (@AracId, @BakimTipi, @BaslangicTarihi, @BitisTarihi, @Maliyet, @Aciklama)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AracId", bakim.AracId);
                    command.Parameters.AddWithValue("@BakimTipi", bakim.BakimTipi);
                    command.Parameters.AddWithValue("@BaslangicTarihi", bakim.BaslangicTarihi);
                    command.Parameters.AddWithValue("@BitisTarihi", bakim.BitisTarihi);
                    command.Parameters.AddWithValue("@Maliyet", bakim.Maliyet);
                    command.Parameters.AddWithValue("@Aciklama", bakim.Aciklama);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(Bakim bakim)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE BakimKayitlari SET BitisTarihi=@BitisTarihi, Maliyet=@Maliyet, Aciklama=@Aciklama WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BitisTarihi", bakim.BitisTarihi);
                    command.Parameters.AddWithValue("@Maliyet", bakim.Maliyet);
                    command.Parameters.AddWithValue("@Aciklama", bakim.Aciklama);
                    command.Parameters.AddWithValue("@Id", bakim.Id);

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
                var query = @"SELECT b.Id, a.Plaka AS Arac, b.BakimTipi, b.BaslangicTarihi, b.BitisTarihi, b.Maliyet, b.Aciklama, b.AracId
                              FROM BakimKayitlari b
                              INNER JOIN Araclar a ON b.AracId = a.Id
                              ORDER BY b.Id DESC";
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
