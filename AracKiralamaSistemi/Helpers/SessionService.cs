using AracKiralamaSistemi.Models;

namespace AracKiralamaSistemi.Helpers
{
    public static class SessionService
    {
        public static Kullanici CurrentUser { get; set; }

        public static void Login(Kullanici user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool IsLoggedIn()
        {
            return CurrentUser != null;
        }

        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Rol == "Yönetici";
        }
    }
}
