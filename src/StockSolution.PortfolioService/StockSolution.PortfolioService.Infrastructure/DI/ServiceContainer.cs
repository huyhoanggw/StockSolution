using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Infrastructure.DI
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services)
        {
            // add grpc 
            services.AddGrpcClient<MarketDataService.Infrastructure.MarketDataService.MarketDataServiceClient>(options =>
            {
                options.Address = new Uri("https://localhost:7004");
            });
            return services;
        }
    }
}
