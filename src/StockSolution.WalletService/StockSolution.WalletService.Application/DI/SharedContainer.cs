using Microsoft.Extensions.DependencyInjection;
using StockSolution.WalletService.Application.Feature.Commands.Wallet.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.DI
{
    public static class SharedContainer
    {
        public static IServiceCollection AddApplicationContainer(this IServiceCollection service)
        {
            service.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(CreateWalletCommand).Assembly));
            return service;
        }
    }
}
