using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("Ayar")]
    public class AyarModel
    {
        public int Id { get; set; }
        public int DilId { get; set; }
        public string SirketAdi { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Keyword { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Faks { get; set; } = string.Empty;
        public string Gsm { get; set; } = string.Empty;
        public string LocMesailer { get; set; } = string.Empty;
    }
}
