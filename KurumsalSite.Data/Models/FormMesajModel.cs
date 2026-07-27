using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("FormMesaj")]
    public class FormMesajModel
    {
        public int Id { get; set; }
        public string Isim { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Konu { get; set; } = string.Empty;
        public string Mesaj { get; set; } = string.Empty;
        public int Durum { get; set; }
    }
}
