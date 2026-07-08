using System;
using System.Data;
using MySql.Data.MySqlClient;
using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.DataAccess
{
    public class KiralamaDAL
    {
        public bool CakismaVarMi(int aracId, DateTime baslangic, DateTime bitis)
        {
            bool cakismaVar = false;
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                // Mevcut kiralamalar içinde, İptal veya Tamamlandı olmayanlar arasında
                // İstenen tarih aralığıyla kesişen kayıt var mı kontrolü
                var query = @"SELECT COUNT(*) FROM Kiralamalar 
                              WHERE AracId = @AracId 
                              AND Durum = 'Aktif'
                              AND (
                                  (BaslangicTarihi <= @Bitis AND BitisTarihi >= @Baslangic)
                              )";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AracId", aracId);
                    command.Parameters.AddWithValue("@Baslangic", baslangic);
                    command.Parameters.AddWithValue("@Bitis", bitis);

                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    if (count > 0)
                    {
                        cakismaVar = true;
                    }
                }
            }
            return cakismaVar;
        }

        public void Ekle(Kiralama kiralama)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "INSERT INTO Kiralamalar (KiralamaNo, MusteriId, AracId, BaslangicTarihi, BitisTarihi, GunSayisi, ToplamTutar, Depozito, Durum) " +
                            "VALUES (@KiralamaNo, @MusteriId, @AracId, @BaslangicTarihi, @BitisTarihi, @GunSayisi, @ToplamTutar, @Depozito, @Durum)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@KiralamaNo", kiralama.KiralamaNo);
                    command.Parameters.AddWithValue("@MusteriId", kiralama.MusteriId);
                    command.Parameters.AddWithValue("@AracId", kiralama.AracId);
                    command.Parameters.AddWithValue("@BaslangicTarihi", kiralama.BaslangicTarihi);
                    command.Parameters.AddWithValue("@BitisTarihi", kiralama.BitisTarihi);
                    command.Parameters.AddWithValue("@GunSayisi", kiralama.GunSayisi);
                    command.Parameters.AddWithValue("@ToplamTutar", kiralama.ToplamTutar);
                    command.Parameters.AddWithValue("@Depozito", kiralama.Depozito);
                    command.Parameters.AddWithValue("@Durum", kiralama.Durum);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DurumGuncelle(int kiralamaId, string yeniDurum)
        {
            using (var connection = new MySqlConnection(DatabaseContext.GetConnectionString()))
            {
                var query = "UPDATE Kiralamalar SET Durum=@Durum WHERE Id=@Id";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Durum", yeniDurum);
                    command.Parameters.AddWithValue("@Id", kiralamaId);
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
                var query = @"SELECT k.Id, k.KiralamaNo, m.AdSoyad AS Musteri, a.Plaka AS Arac, 
                                     k.BaslangicTarihi, k.BitisTarihi, k.GunSayisi, k.ToplamTutar, k.Depozito, k.Durum,
                                     k.MusteriId, k.AracId
                              FROM Kiralamalar k
                              INNER JOIN Musteriler m ON k.MusteriId = m.Id
                              INNER JOIN Araclar a ON k.AracId = a.Id
                              ORDER BY k.Id DESC";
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
