using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class AracDAL
    {
        public void Ekle(Arac arac)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "INSERT INTO Araclar (Plaka, MarkaId, ModelId, ModelYili, Renk, GunlukFiyat, Durum, Km, SasiNo, SigortaBitis, MuayeneBitis, Aciklama) " +
                            "VALUES (@Plaka, @MarkaId, @ModelId, @ModelYili, @Renk, @GunlukFiyat, @Durum, @Km, @SasiNo, @SigortaBitis, @MuayeneBitis, @Aciklama)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Plaka", arac.Plaka);
                    command.Parameters.AddWithValue("@MarkaId", arac.MarkaId);
                    command.Parameters.AddWithValue("@ModelId", arac.ModelId);
                    command.Parameters.AddWithValue("@ModelYili", arac.ModelYili);
                    command.Parameters.AddWithValue("@Renk", arac.Renk);
                    command.Parameters.AddWithValue("@GunlukFiyat", arac.GunlukFiyat);
                    command.Parameters.AddWithValue("@Durum", arac.Durum);
                    command.Parameters.AddWithValue("@Km", arac.Km);
                    command.Parameters.AddWithValue("@SasiNo", arac.SasiNo);
                    command.Parameters.AddWithValue("@SigortaBitis", arac.SigortaBitis);
                    command.Parameters.AddWithValue("@MuayeneBitis", arac.MuayeneBitis);
                    command.Parameters.AddWithValue("@Aciklama", arac.Aciklama);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(Arac arac)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE Araclar SET Plaka=@Plaka, MarkaId=@MarkaId, ModelId=@ModelId, ModelYili=@ModelYili, " +
                            "Renk=@Renk, GunlukFiyat=@GunlukFiyat, Durum=@Durum, Km=@Km, SasiNo=@SasiNo, " +
                            "SigortaBitis=@SigortaBitis, MuayeneBitis=@MuayeneBitis, Aciklama=@Aciklama WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Plaka", arac.Plaka);
                    command.Parameters.AddWithValue("@MarkaId", arac.MarkaId);
                    command.Parameters.AddWithValue("@ModelId", arac.ModelId);
                    command.Parameters.AddWithValue("@ModelYili", arac.ModelYili);
                    command.Parameters.AddWithValue("@Renk", arac.Renk);
                    command.Parameters.AddWithValue("@GunlukFiyat", arac.GunlukFiyat);
                    command.Parameters.AddWithValue("@Durum", arac.Durum);
                    command.Parameters.AddWithValue("@Km", arac.Km);
                    command.Parameters.AddWithValue("@SasiNo", arac.SasiNo);
                    command.Parameters.AddWithValue("@SigortaBitis", arac.SigortaBitis);
                    command.Parameters.AddWithValue("@MuayeneBitis", arac.MuayeneBitis);
                    command.Parameters.AddWithValue("@Aciklama", arac.Aciklama);
                    command.Parameters.AddWithValue("@Id", arac.Id);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "DELETE FROM Araclar WHERE Id=@Id";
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
                var query = @"SELECT a.Id, a.Plaka, mk.MarkaAdi AS Marka, md.ModelAdi AS Model, a.ModelYili, 
                                     a.Renk, a.GunlukFiyat, a.Durum, a.Km, a.SasiNo, 
                                     a.SigortaBitis, a.MuayeneBitis, a.Aciklama,
                                     a.MarkaId, a.ModelId 
                              FROM Araclar a
                              INNER JOIN AracMarkalari mk ON a.MarkaId = mk.Id
                              INNER JOIN AracModelleri md ON a.ModelId = md.Id
                              ORDER BY a.Id DESC";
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

        public void DurumGuncelle(int aracId, string yeniDurum)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE Araclar SET Durum=@Durum WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Durum", yeniDurum);
                    command.Parameters.AddWithValue("@Id", aracId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
