using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockSolution.SharedLibrary.DI;
using StockSolution.SqlServer.DI;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using StockSolution.WalletService.Infrastructure.Database;
using StockSolution.WalletService.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Infrastructure.DI
{
    public static class SharedContainer
    {
        public static IServiceCollection AddContainerInfrastructure(this IServiceCollection services, IConfiguration config, string fileName)
        {
            services.AddSharedServices(config, fileName);
            services.AddSqlserverUnitOfWork<WalletDbContext>(config);
            services.AddScoped<IWalletRepository, WalletRepository>();
            services.AddScoped<IWalletReservationRepository, WalletReservationRepository>();
            services.AddScoped<IWalletTransactionRepository, WalletTransactionRepository>();


            return services;
        }
        public static IApplicationBuilder UseInfrastructurePolicies(this IApplicationBuilder builder)
        {
            builder.UseSharedPolicies();
            return builder;
        }
    }
}
