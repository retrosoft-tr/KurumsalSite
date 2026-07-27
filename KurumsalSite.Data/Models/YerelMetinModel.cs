using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("YerelMetin")]
    public class YerelMetinModel
    {
        public int Id { get; set; }
        public int RefId { get; set; }
        public int DilId { get; set; }
        public string Kaynak { get; set; } = string.Empty;
        public string Metin { get; set; } = string.Empty;
    }
}
