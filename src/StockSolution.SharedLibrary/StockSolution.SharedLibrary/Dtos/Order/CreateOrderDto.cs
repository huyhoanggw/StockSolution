using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SharedLibrary.Dtos.Order
{
    public record CreateOrderDto
    {
        public Guid PortfolioId { get; set; }
        public int Quantity { get; set; }
        public Guid UserId { get; set; }
        public string Symbol { get; set; }
        public decimal AveragePrice { get; set; }
        public OrderTypesDto OrderType { get; set; }
        public OrderStatusDto Status { get; set; }
    }
}
