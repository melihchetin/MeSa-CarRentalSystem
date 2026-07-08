using System;

namespace AracKiralamaSistemi.Models
{
    public class Kiralama
    {
        public int Id { get; set; }
        public string KiralamaNo { get; set; }
        public int MusteriId { get; set; }
        public int AracId { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public int GunSayisi { get; set; }
        public decimal ToplamTutar { get; set; }
        public decimal Depozito { get; set; }
        public string Durum { get; set; } // Aktif, Tamamlandı, İptal
    }
}
