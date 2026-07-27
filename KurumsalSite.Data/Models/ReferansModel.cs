using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("Referans")]
    public class ReferansModel
    {
        public long Id { get; set; }
        public string FirmaAdi { get; set; } = string.Empty;
        public string Yetkili { get; set; } = string.Empty;
        public string Logo { get; set; } = string.Empty;
        public string FaaliyetAlani { get; set; } = string.Empty;
        public string Telefonlar { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Sehir { get; set; } = string.Empty;
        public string Ilce { get; set; } = string.Empty;
    }
}
