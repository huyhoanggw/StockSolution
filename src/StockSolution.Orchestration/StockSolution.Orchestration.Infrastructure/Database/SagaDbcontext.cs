using Microsoft.EntityFrameworkCore;
using StockSolution.Orchestration.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Infrastructure.Database
{
    public class SagaDbcontext : DbContext
    {
        public SagaDbcontext(DbContextOptions options) : base(options)
        {

        }

        protected SagaDbcontext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StockSaga>(options =>
            {
                options.HasKey(x => x.Id);
                options.Property(x => x.OrderId).IsRequired();
                options.Property(x => x.UserId).IsRequired();
                options.Property(x => x.Status).IsRequired();
                options.Property(x => x.FailureReason).HasMaxLength(500);
                options.Property(x => x.UpdatedAt).IsRequired();
            });
            modelBuilder.Entity<OutBoxMessage>(options =>
            {
                options.HasKey(x => x.Id);
                options.Property(x => x.Payload).IsRequired();
                options.HasIndex(x => x.ProcessedAt);
            });
            modelBuilder.Entity<InBoxMessage>(options =>
            {
                options.HasIndex(x => new { x.Id, x.Consumer }).IsUnique();
            });

        }

        public DbSet<StockSaga> StockSagas { get; set; }
        public DbSet<OutBoxMessage> OutBoxMessages { get; set; }
        public DbSet<InBoxMessage> InBoxMessages { get; set; }
    }
}
