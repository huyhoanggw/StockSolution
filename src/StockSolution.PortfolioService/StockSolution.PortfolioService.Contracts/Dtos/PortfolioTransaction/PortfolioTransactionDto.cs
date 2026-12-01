using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Contracts.Dtos.PortfolioTransaction
{
    public record PortfolioTransactionDto
    {
        public Guid PortfolioId { get; set; }
        public decimal Price { get; set; }
        public string Symbol { get; set; }
        public decimal Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public TransactionTypeDto TransactionType { get; set; }
    }
}
