using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockSolution.SharedLibrary.DI;
using StockSolution.SqlServer.DI;
using StockSolution.WalletService.Infrastructure.Database;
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
            return services;
        }
    }
}
