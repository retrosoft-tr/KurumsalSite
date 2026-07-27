using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("Dil")]
    public class DilModel
    {
        public long Id { get; set; }
        public long Sira { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string SeoKodu { get; set; } = string.Empty;
        public string Bayrak { get; set; } = string.Empty;
    }
}
