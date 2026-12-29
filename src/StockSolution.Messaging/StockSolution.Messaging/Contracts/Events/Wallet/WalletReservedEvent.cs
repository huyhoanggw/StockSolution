using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Events.Wallet
{
    public record WalletReservedEvent(
    Guid OrderId,
    Guid ReservationId,
    decimal Amount
);
}
