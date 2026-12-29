using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Commands.Wallet
{
    public record ReserveWalletCommand(
    Guid OrderId,
    Guid UserId,
    decimal Amount
);
}
