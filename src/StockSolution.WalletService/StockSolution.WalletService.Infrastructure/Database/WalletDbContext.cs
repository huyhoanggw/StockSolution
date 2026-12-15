using Microsoft.EntityFrameworkCore;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Infrastructure.Database
{
    public class WalletDbContext : DbContext
    {
        public WalletDbContext(DbContextOptions options) : base(options)
        {
        }

        protected WalletDbContext()
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Wallet>(options =>
            {
                options.Property(x => x.RowVersion).IsRowVersion();
                options.HasKey(x => x.Id);
                options.Property(x => x.UserId).IsUnicode();
                options.Property(x => x.AvailableBalance).HasPrecision(18, 2);
                options.Property(x => x.ReservedBalance).HasPrecision(18, 2);
                options.HasMany(x => x.WalletReservations).WithOne(x => x.Wallet).HasForeignKey(x => x.WalletId);
                options.HasMany(x => x.WalletTransactions).WithOne(x => x.Wallet).HasForeignKey(x => x.WalletId);
            }
          );
            modelBuilder.Entity<WalletReservation>(options =>
            {
                options.HasKey(x => x.Id);
                options.Property(x => x.Amount).HasPrecision(18, 2);
                options.HasIndex(x => x.OrderId)
                 .IsUnique();
            });
            modelBuilder.Entity<WalletTransaction>(options =>
            {
                options.HasKey(x => x.Id);
                options.HasIndex(x => x.IdempotencyKey).HasFilter("[IdempotencyKey] IS NOT NULL").IsUnique();
            });
        }
        public DbSet<Wallet> Wallet { get; set; }
        public DbSet<WalletReservation> WalletReservation { get; set; }
        public DbSet<WalletTransaction> WalletTransaction { get; set; }
    }
}
