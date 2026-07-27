using KurumsalSite.Models;
using Microsoft.EntityFrameworkCore;

namespace KurumsalSite.Data
{
    public class KurumsalDbContext(DbContextOptions<KurumsalDbContext> options) : DbContext(options)
    {
        public DbSet<AyarModel> Ayarlar { get; set; }
        public DbSet<AktiviteLogModel> Aktiviteler { get; set; }
        public DbSet<ReferansModel> Referanslar { get; set; }
        public DbSet<BildirimModel> Bildirimler { get; set; }
        public DbSet<DilModel> Diller { get; set; }
        public DbSet<FormMesajModel> FormMesajlari { get; set; }
        public DbSet<HataLogModel> HataLoglari { get; set; }
        public DbSet<KullaniciModel> Kullanicilar { get; set; }
        public DbSet<MailHesapModel> MailHesaplari { get; set; }
        public DbSet<NavBarMenuModel> NavBarMenuler { get; set; }
        public DbSet<SliderModel> Sliders { get; set; }
        public DbSet<YerelMetinModel> YerelMetinler { get; set; }
        public DbSet<SocialLinkModel> SosyalLinkler { get; set; }
        public DbSet<YerelSayfaModel> YerelSayfalar { get; set; }
    }
}