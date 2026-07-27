using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("NavBarMenu")]
    public class NavBarMenuModel
    {
        public long Id { get; set; }
        public int TreeId { get; set; }
        public int Sira { get; set; }
        public string Link { get; set; } = string.Empty;
        public int PageId { get; set; }
        public string LocBaslik { get; set; } = string.Empty;
    }
}
