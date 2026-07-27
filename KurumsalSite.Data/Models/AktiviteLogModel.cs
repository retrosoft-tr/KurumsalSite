using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("AktiviteLog")]
    public class AktiviteLogModel
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public DateTime Tarih { get; set; }
        public string Aktivite { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
    }
}