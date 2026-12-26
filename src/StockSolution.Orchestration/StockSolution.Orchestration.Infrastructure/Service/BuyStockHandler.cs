using Microsoft.EntityFrameworkCore;
using StockSolution.Orchestration.Application.IRepositories;
using StockSolution.Orchestration.Application.Sagas.BuyStocks;
using StockSolution.Orchestration.Infrastructure.Database;
using StockSolution.SharedLibrary.Events.Order;
using StockSolution.SharedLibrary.Events.Wallet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Infrastructure.Service
{
    public class BuyStockHandler(SagaDbcontext sagaDbcontext, IOutboxMessageRepository outboxMessage) : IBuyStocks
    {
        public Task HandleOrderExecutedAsync(OrderExecutedEvent message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task HandleWalletRejectedAsync(WalletRejectedEvent message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task HandleWalletReservedAsync(WalletReservedEvent message, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task StartAsync(OrderCreatedEvent message, CancellationToken cancellationToken)
        {
            using var transaction = sagaDbcontext.Database.BeginTransaction();
            //     var alreadyProcessed = sagaDbcontext.OutBoxMessages.AnyAsync(x => x.Id);
            return Task.CompletedTask;
        }
    }
}
