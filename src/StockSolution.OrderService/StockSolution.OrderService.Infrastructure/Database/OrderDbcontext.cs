using Microsoft.EntityFrameworkCore;
using StockSolution.OrderService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Infrastructure.Database
{
    public class OrderDbcontext : DbContext
    {
        public OrderDbcontext(DbContextOptions options) : base(options)
        {
        }

        protected OrderDbcontext()
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order>(options =>
            {
                options.HasKey(x => x.Id);
                options.Property(x => x.RowVersion).IsRowVersion();
                options.HasIndex(x => new { x.PortfolioId, x.OrderType });
                options.HasIndex(x => new { x.CreateAt, x.Symbol, x.Status });

            });
        }
    }
}
