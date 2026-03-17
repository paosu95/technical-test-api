using Microsoft.EntityFrameworkCore;
using TechnicalTest.Models;

namespace TechnicalTest.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Enterprise> Enterprises => Set<Enterprise>();
        public DbSet<Code> Codes => Set<Code>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Enterprise>(entity =>
            {
                entity.ToTable("enterprises");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Gln)
                    .IsRequired();
            });

            modelBuilder.Entity<Code>(entity =>
            {
                entity.ToTable("codes");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasOne(c => c.Owner)
                    .WithMany(e => e.Codes)
                    .HasForeignKey(c => c.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}