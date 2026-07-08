using System;

namespace AracKiralamaSistemi.Models
{
    public class Odeme
    {
        public int Id { get; set; }
        public int KiralamaId { get; set; }
        public DateTime OdemeTarihi { get; set; }
        public string OdemeTipi { get; set; } // Nakit, Kredi Kartı, Havale / EFT
        public decimal Tutar { get; set; }
    }
}
