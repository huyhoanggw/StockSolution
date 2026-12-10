using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SharedLibrary.Dtos.Order
{
    public record OrderDto
    {
        public Guid Id { get; set; }
        public Guid PortfolioId { get; set; }
        public int Quantity { get; set; }
        public string Symbol { get; set; }
        public decimal AveragePrice { get; set; }
        public OrderTypesDto OrderType { get; set; }
        public OrderStatusDto Status { get; set; }
    }
}
