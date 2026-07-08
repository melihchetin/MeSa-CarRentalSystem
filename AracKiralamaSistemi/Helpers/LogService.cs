using System;
using System.IO;

namespace AracKiralamaSistemi.Helpers
{
    public static class LogService
    {
        private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        public static void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public static void LogError(string message, Exception ex = null)
        {
            string errorMessage = ex != null ? $"{message} - Exception: {ex.Message}" : message;
            WriteLog("ERROR", errorMessage);
        }

        private static void WriteLog(string level, string message)
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }

                string logFilePath = Path.Combine(LogDirectory, $"log_{DateTime.Now:yyyyMMdd}.txt");
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] - Kullanıcı: {SessionService.CurrentUser?.KullaniciAdi ?? "Sistem"} - {message}{Environment.NewLine}";

                File.AppendAllText(logFilePath, logEntry);
            }
            catch
            {
                // Log yazarken hata olursa yutuyoruz, uygulamayı çökertmemek için.
            }
        }
    }
}
