using StockSolution.SharedLibrary.Dtos.Wallet.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SharedLibrary.Dtos.Wallet
{
    public record WalletTransactionDto
    {
        public Guid WalletId { get; set; }
        public Guid OrderId { get; set; }
        public TransactionTypeDto Type { get; set; }
        public Enums.TransactionStatusDto Status { get; set; }
        public decimal Amount { get; set; }
    }
}
