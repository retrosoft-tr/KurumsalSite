using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("SocialLink")]
    public class SocialLinkModel
    {
        public long Id { get; set; }
        public int Sira { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool Aktif { get; set; }
    }
}
