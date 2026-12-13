using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.DI
{
    public static class SharedContainer
    {
        public static IServiceCollection AddContainerApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SharedContainer).Assembly));

            return services;
        }
    }
}
