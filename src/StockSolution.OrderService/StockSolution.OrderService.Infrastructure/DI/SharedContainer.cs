using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockSolution.OrderService.Application.Abstractions.PortfolioServiceGrpc;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.OrderService.Infrastructure.Database;
using StockSolution.OrderService.Infrastructure.Grpc.Client.Service;
using StockSolution.OrderService.Infrastructure.Repositories;
using StockSolution.SharedLibrary.DI;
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
        public static IServiceCollection AddContainerInfrastructure(this IServiceCollection services, IConfiguration config, string fileName)
        {

            services.AddSharedServices(config, fileName);
            services.AddSqlserverUnitOfWork<OrderDbcontext>(config);
            services.AddScoped<IPortfolioServiceGrpc, PortfolioServiceGrpc>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            return services;
        }
        public static IApplicationBuilder UsePoliciesInfrastructure(this IApplicationBuilder app)
        {
            app.UseSharedPolicies();
            return app;
        }
    }
}
