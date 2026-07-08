using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class MusteriDAL
    {
        public void Ekle(Musteri musteri)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "INSERT INTO Musteriler (TcNo, AdSoyad, Telefon, Email, Adres, EhliyetNo, EhliyetVerilisTarihi) " +
                            "VALUES (@TcNo, @AdSoyad, @Telefon, @Email, @Adres, @EhliyetNo, @EhliyetVerilisTarihi)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TcNo", musteri.TcNo);
                    command.Parameters.AddWithValue("@AdSoyad", musteri.AdSoyad);
                    command.Parameters.AddWithValue("@Telefon", musteri.Telefon);
                    command.Parameters.AddWithValue("@Email", musteri.Email);
                    command.Parameters.AddWithValue("@Adres", musteri.Adres);
                    command.Parameters.AddWithValue("@EhliyetNo", musteri.EhliyetNo);
                    command.Parameters.AddWithValue("@EhliyetVerilisTarihi", musteri.EhliyetVerilisTarihi);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Guncelle(Musteri musteri)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE Musteriler SET TcNo=@TcNo, AdSoyad=@AdSoyad, Telefon=@Telefon, Email=@Email, " +
                            "Adres=@Adres, EhliyetNo=@EhliyetNo, EhliyetVerilisTarihi=@EhliyetVerilisTarihi WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TcNo", musteri.TcNo);
                    command.Parameters.AddWithValue("@AdSoyad", musteri.AdSoyad);
                    command.Parameters.AddWithValue("@Telefon", musteri.Telefon);
                    command.Parameters.AddWithValue("@Email", musteri.Email);
                    command.Parameters.AddWithValue("@Adres", musteri.Adres);
                    command.Parameters.AddWithValue("@EhliyetNo", musteri.EhliyetNo);
                    command.Parameters.AddWithValue("@EhliyetVerilisTarihi", musteri.EhliyetVerilisTarihi);
                    command.Parameters.AddWithValue("@Id", musteri.Id);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Sil(int id)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "DELETE FROM Musteriler WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Musteri> TumunuGetir()
        {
            var liste = new List<Musteri>();
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "SELECT * FROM Musteriler ORDER BY AdSoyad";
                using (var command = new MySqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Musteri
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                TcNo = reader["TcNo"].ToString(),
                                AdSoyad = reader["AdSoyad"].ToString(),
                                Telefon = reader["Telefon"].ToString(),
                                Email = reader["Email"].ToString(),
                                Adres = reader["Adres"].ToString(),
                                EhliyetNo = reader["EhliyetNo"].ToString(),
                                EhliyetVerilisTarihi = Convert.ToDateTime(reader["EhliyetVerilisTarihi"])
                            });
                        }
                    }
                }
            }
            return liste;
        }
    }
}
