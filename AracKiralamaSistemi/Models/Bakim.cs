using System;

namespace AracKiralamaSistemi.Models
{
    public class Bakim
    {
        public int Id { get; set; }
        public int AracId { get; set; }
        public string BakimTipi { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public decimal Maliyet { get; set; }
        public string Aciklama { get; set; }
    }
}
