using System;

namespace AracKiralamaSistemi.Models
{
    public class Arac
    {
        public int Id { get; set; }
        public string Plaka { get; set; }
        public int MarkaId { get; set; }
        public int ModelId { get; set; }
        public int ModelYili { get; set; }
        public string Renk { get; set; }
        public decimal GunlukFiyat { get; set; }
        public string Durum { get; set; } // Müsait, Kirada, Bakımda, Rezerve
        public int Km { get; set; }
        public string SasiNo { get; set; }
        public DateTime SigortaBitis { get; set; }
        public DateTime MuayeneBitis { get; set; }
        public string Aciklama { get; set; }
    }
}
