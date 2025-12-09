using DreamTranslatorApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DreamTranslatorApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet'ler
        public DbSet<User> Users => Set<User>();
        public DbSet<Dream> Dreams => Set<Dream>();
        public DbSet<Interpretation> Interpretations => Set<Interpretation>();
        public DbSet<MLFeatures> MLFeatures => Set<MLFeatures>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tablo isimleri
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Dream>().ToTable("Dreams");
            modelBuilder.Entity<Interpretation>().ToTable("Interpretations");
            modelBuilder.Entity<MLFeatures>().ToTable("MLFeatures");

            // İlişkiler
            modelBuilder.Entity<Dream>()
                .HasOne(d => d.User)
                .WithMany(u => u.Dreams)
                .HasForeignKey(d => d.UserId);

            modelBuilder.Entity<Interpretation>()
                .HasOne(i => i.Dream)
                .WithMany(d => d.Interpretations)
                .HasForeignKey(i => i.DreamId);

            modelBuilder.Entity<MLFeatures>()
                .HasKey(m => m.DreamId);

            modelBuilder.Entity<MLFeatures>()
                .HasOne(m => m.Dream)
                .WithOne(d => d.MLFeatures)
                .HasForeignKey<MLFeatures>(m => m.DreamId);
        }
    }
}
