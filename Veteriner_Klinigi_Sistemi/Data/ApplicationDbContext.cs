using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Veteriner_Klinigi_Sistemi.Models;

namespace Veteriner_Klinigi_Sistemi.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Klinik> Klinikler { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<Hayvan> Hayvanlar { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<VeterinerHekim> Veterinerler { get; set; }
        public DbSet<AsiKaydi> AsiKayitlari { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<VeterinerHekim>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            


        }
    }

}
