using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("Bildirim")]
    public class BildirimModel
    {
        public int Id { get; set; }
        public string Konu { get; set; } = string.Empty;
        public string Mesaj { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public int Statu { get; set; }
        public string Gorenler { get; set; } = string.Empty;
    }
}
