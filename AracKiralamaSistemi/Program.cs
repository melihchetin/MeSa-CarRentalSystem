qusing System;
using System.Windows.Forms;
using AracKiralamaSistemi.DataAccess;
using AracKiralamaSistemi.Forms;
using AracKiralamaSistemi.Helpers;

namespace AracKiralamaSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseInitializer.Initialize();
                LogService.LogInfo("Uygulama başlatıldı ve veritabanı kontrol edildi.");
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                LogService.LogError("Uygulama başlatılırken kritik hata", ex);
                MessageBox.Show("Sistem başlatılırken bir hata oluştu:\n" + ex.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}