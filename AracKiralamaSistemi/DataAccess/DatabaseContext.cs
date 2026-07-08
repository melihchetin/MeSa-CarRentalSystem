using System.Configuration;
using MySql.Data.MySqlClient;

namespace AracKiralamaSistemi.DataAccess
{
    public static class DatabaseContext
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public static string GetServerConnectionString()
        {
            // Veritabanı oluşturmak için veritabanı adı olmadan bağlantı
            var builder = new MySqlConnectionStringBuilder(GetConnectionString());
            builder.Database = "";
            return builder.ConnectionString;
        }

        public static string GetDatabaseName()
        {
            var builder = new MySqlConnectionStringBuilder(GetConnectionString());
            return builder.Database;
        }
    }
}
