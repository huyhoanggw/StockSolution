using Microsoft.Extensions.DependencyInjection;
using StockSolution.Messaging.Abstractions;
using StockSolution.Messaging.Contracts.Commands.MarketData;
using StockSolution.Messaging.Contracts.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Kafka
{
    public class EventDispatcher : IEventDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public EventDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task DispatcherAsync(string messageType, string payload, CancellationToken token)
        {
            switch (messageType)
            {
                case nameof(SyncStockCommand):
                    // lay phan payload tu message chuyen qua integrationMessage
                    var stockMessage = JsonSerializer.Deserialize<IntegrationMessage<SyncStockCommand>>(payload);
                    if (stockMessage is null) throw new Exception("Invalid SyncStockCommand");
                    var stockHandler = _serviceProvider.GetRequiredService<IEventHandler<SyncStockCommand>>();
                    await stockHandler.HandleAsync(stockMessage, token);
                    break;
                default:
                    throw new NotSupportedException(
                      $"Message type {messageType} is not supported");

            }

        }
    }
}
