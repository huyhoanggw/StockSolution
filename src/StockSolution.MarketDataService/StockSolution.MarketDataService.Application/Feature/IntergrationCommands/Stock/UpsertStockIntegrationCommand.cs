using Azure.Core;
using StockSolution.MarketDataService.Application.IRepository;
using StockSolution.Messaging.Abstractions;
using StockSolution.Messaging.Contracts.Commands.MarketData;
using StockSolution.Messaging.Contracts.Integration;
using StockSolution.SharedLibrary.Logs;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.MarketDataService.Application.Feature.IntergrationCommands.Stock
{
    public class UpsertStockIntegrationCommand(IStockRepository stockRepository) : IEventHandler<SyncStockCommand>
    {
        public async Task HandleAsync(IntegrationMessage<SyncStockCommand> integration, CancellationToken cancellationToken)
        {
            LogException.LogToFile("UpsertStockIntegrationCommand Begin:");
            await stockRepository.UpsertAsync(new Domain.Entities.Stock()
            {
                Symbol = integration.Data.Symbol,
                Name = integration.Data.Name,
                Exchange = integration.Data.Exchange
            });
            LogException.LogToFile("UpsertStockIntegrationCommand End:");
        }
    }
}
