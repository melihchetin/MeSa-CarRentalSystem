using System;

namespace AracKiralamaSistemi.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string TcNo { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string EhliyetNo { get; set; }
        public DateTime EhliyetVerilisTarihi { get; set; }
    }
}
