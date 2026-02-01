using Microsoft.EntityFrameworkCore;
using Webapi.Entities;

namespace Webapi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<CreditCard> CreditCards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure AppUser
            modelBuilder.Entity<AppUser>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<AppUser>()
                .Property(u => u.UserName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<AppUser>()
                .Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(255);

            // Configure Bank
            modelBuilder.Entity<Bank>()
                .HasKey(b => b.BankCode);

            modelBuilder.Entity<Bank>()
                .Property(b => b.BankCode)
                .HasMaxLength(3)
                .IsFixedLength();

            // Configure CreditCard
            modelBuilder.Entity<CreditCard>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<CreditCard>()
                .Property(c => c.CardNumber)
                .HasMaxLength(16)
                .IsFixedLength();

            modelBuilder.Entity<CreditCard>()
                .Property(c => c.BankCode)
                .HasMaxLength(3)
                .IsFixedLength();

            // Add foreign key relationship from CreditCard to Bank
            modelBuilder.Entity<CreditCard>()
                .HasOne<Bank>()
                .WithMany()
                .HasForeignKey(c => c.BankCode)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
