using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("Slider")]
    public class SliderModel
    {
        public int Id { get; set; }
        public int Sira { get; set; }
        public string Resim { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string LocBaslik { get; set; } = string.Empty;
        public string LocYazi { get; set; } = string.Empty;
        public int Stil { get; set; }
        public bool Aktif { get; set; }
    }
}
