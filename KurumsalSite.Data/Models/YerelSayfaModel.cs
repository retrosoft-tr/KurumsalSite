namespace KurumsalSite.Models
{
    public class YerelSayfaModel
    {
        public int Id { get; set; }
        public int Sira { get; set; }
        public int Tip { get; set; }
        public string SeoYazisi { get; set; } = string.Empty;
        public string Resim { get; set; } = string.Empty;
        public string LocBaslik { get; set; } = string.Empty;
        public string LocIcerik { get; set; } = string.Empty;
    }
}
