using Microsoft.Extensions.DependencyInjection;
using StockSolution.Messaging.Abstractions;
using StockSolution.Messaging.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.DI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddKafka(this IServiceCollection services, string[] topics, string groupId)
        {
            services.AddSingleton<IKafkaProducer, KafkaProducer>();
            services.AddSingleton<KafkaConsumer>(sp =>
            {

                var scope = sp.GetRequiredService<IServiceScopeFactory>();
                return new KafkaConsumer(topics, groupId, scope);
            });
            services.AddSingleton<IKafkaConsumer>(sp =>
           {
               return sp.GetRequiredService<KafkaConsumer>();
           });

            services.AddHostedService<KafkaConsumer>(sp =>
            {
                return sp.GetRequiredService<KafkaConsumer>();
            });
            services.AddSingleton<IEventDispatcher, EventDispatcher>();
            return services;
        }

        public static IServiceScopeFactory kafkaPolicies(this IServiceScopeFactory _scope)
        {
            return _scope;
        }
    }
}
