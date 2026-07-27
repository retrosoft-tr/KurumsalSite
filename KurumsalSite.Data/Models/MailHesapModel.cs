using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalSite.Models
{
    [Table("MailHesap")]
    public class MailHesapModel
    {
        public int Id { get; set; }
        public int Tip { get; set; }
        public string MailAdress { get; set; } = string.Empty;
        public string SmtpServer { get; set; } = string.Empty;
        public string MailPassword { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public bool SslEnable { get; set; }
    }

    public enum MailHesapTipleri
    {
        AdminMail,
        InfoMail,
        SupportMail,
        NoReplyMail,
        ErrorMail,
        Other,
    }
}
