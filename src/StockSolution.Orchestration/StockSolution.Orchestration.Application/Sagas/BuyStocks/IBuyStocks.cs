using StockSolution.SharedLibrary.Events.Order;
using StockSolution.SharedLibrary.Events.Wallet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Application.Sagas.BuyStocks
{
    public interface IBuyStocks
    {
        Task StartAsync(
      OrderCreatedEvent message,
      CancellationToken cancellationToken);

        Task HandleWalletReservedAsync(
            WalletReservedEvent message,
            CancellationToken cancellationToken);

        Task HandleWalletRejectedAsync(
            WalletRejectedEvent message,
            CancellationToken cancellationToken);

        Task HandleOrderExecutedAsync(
            OrderExecutedEvent message,
            CancellationToken cancellationToken);
    }
}
