using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockSolution.OrderService.Application.Abstractions.PortfolioServiceGrpc;
using StockSolution.OrderService.Infrastructure.Database;
using StockSolution.OrderService.Infrastructure.Grpc.Client.Service;
using StockSolution.SqlServer.DI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Infrastructure.DI
{
    public static class SharedContainer
    {
        public static IServiceCollection AddContainerInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddSqlserverUnitOfWork<OrderDbcontext>(config);
            services.AddScoped<IPortfolioServiceGrpc, PortfolioServiceGrpc>();
            return services;
        }
    }
}
