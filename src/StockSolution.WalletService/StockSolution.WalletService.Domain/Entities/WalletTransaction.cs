using StockSolution.SqlServer;
using StockSolution.WalletService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace StockSolution.WalletService.Domain.Entities
{
    public class WalletTransaction : BaseEntity
    {
        public Guid WalletId { get; set; }
        public Guid OrderId { get; set; }
        public string? IdempotencyKey { get; set; }
        public TransactionType Type { get; set; }
        public Enums.TransactionStatus Status { get; set; }
        public decimal Amount { get; set; }
        public Wallet Wallet { get; set; }
    }
}
