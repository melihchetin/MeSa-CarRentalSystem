using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class KullaniciDAL
    {
        public Kullanici GirisYap(string kullaniciAdi, string sifreHash)
        {
            Kullanici kullanici = null;
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "SELECT * FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    command.Parameters.AddWithValue("@Sifre", sifreHash);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            kullanici = new Kullanici
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                AdSoyad = reader["AdSoyad"].ToString(),
                                KullaniciAdi = reader["KullaniciAdi"].ToString(),
                                Sifre = reader["Sifre"].ToString(),
                                Rol = reader["Rol"].ToString(),
                                SonGiris = reader["SonGiris"] != DBNull.Value ? Convert.ToDateTime(reader["SonGiris"]) : (DateTime?)null
                            };
                        }
                    }
                }
            }

            if (kullanici != null)
            {
                GuncelleSonGiris(kullanici.Id);
            }

            return kullanici;
        }

        public void GuncelleSonGiris(int kullaniciId)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE Kullanicilar SET SonGiris = @SonGiris WHERE Id = @Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SonGiris", DateTime.Now);
                    command.Parameters.AddWithValue("@Id", kullaniciId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
