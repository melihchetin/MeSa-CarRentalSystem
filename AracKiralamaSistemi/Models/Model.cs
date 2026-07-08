using System;

namespace AracKiralamaSistemi.Models
{
    public class Model
    {
        public int Id { get; set; }
        public int MarkaId { get; set; }
        public string ModelAdi { get; set; }
        public string Segment { get; set; }
        public string YakitTipi { get; set; }
        public string VitesTipi { get; set; }

        // Navigation property
        public Marka Marka { get; set; }
    }
}
