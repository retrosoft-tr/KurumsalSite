using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("Kullanici")]
    public class KullaniciModel
    {
        public int Id { get; set; }
        public int ParentId { get; set; }
        public string AdiSoyadi { get; set; } = string.Empty;
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string Tel { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public bool AdminUser { get; set; }
        public bool Aktif { get; set; }
        public string Style { get; set; } = string.Empty;
        public string Resim { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
    }
}
