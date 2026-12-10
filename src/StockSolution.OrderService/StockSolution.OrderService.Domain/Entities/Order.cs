using StockSolution.OrderService.Domain.Enums;
using StockSolution.SharedLibrary.SqlServer;
using StockSolution.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid PortfolioId { get; set; }
        public int Quantity { get; set; }
        public Guid UserId { get; set; }
        public string Symbol { get; set; }
        public OrderStatus Status { get; set; }
        public decimal AveragePrice { get; set; }
        public OrderType OrderType { get; set; }
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
        public DateTime? UpdatedAt { get; set; }
    }
}
