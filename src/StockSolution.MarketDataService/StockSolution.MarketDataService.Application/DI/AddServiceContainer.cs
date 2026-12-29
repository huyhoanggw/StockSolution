using Microsoft.Extensions.DependencyInjection;
using StockSolution.MarketDataService.Application.Feature.Commands.StockPrice.UpsertStockPrice;
using StockSolution.MarketDataService.Application.Feature.IntergrationCommands.Stock;
using StockSolution.Messaging.Abstractions;
using StockSolution.Messaging.Contracts.Commands.MarketData;
using StockSolution.Messaging.DI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.MarketDataService.Application.DI
{
    public static class AddServiceContainer
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AddServiceContainer).Assembly));
            services.AddKafka(new[] { "SyncStockCommand" }, "marketdata-group");
            services.AddSingleton<IEventHandler<SyncStockCommand>, UpsertStockIntegrationCommand>();

            return services;
        }
    }
}
