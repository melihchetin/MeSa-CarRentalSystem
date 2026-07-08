using System;

namespace AracKiralamaSistemi.Models
{
    public class Ceza
    {
        public int Id { get; set; }
        public int AracId { get; set; }
        public int MusteriId { get; set; }
        public decimal CezaTutari { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        public bool OdendiMi { get; set; }
    }
}
