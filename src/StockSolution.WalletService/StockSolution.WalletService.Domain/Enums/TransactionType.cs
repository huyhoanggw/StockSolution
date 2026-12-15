using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Domain.Enums
{
    public enum TransactionType
    {
        Deposit = 1,
        Withdraw = 2,
        Reserve = 3,
        Capture = 4,
        Release = 5
    }
}
