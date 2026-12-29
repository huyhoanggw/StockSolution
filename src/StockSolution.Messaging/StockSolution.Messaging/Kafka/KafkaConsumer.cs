using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StockSolution.Messaging.Abstractions;
using StockSolution.SharedLibrary.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Kafka
{
    public class KafkaConsumer : BackgroundService, IKafkaConsumer
    {
        private readonly IServiceScopeFactory _scopeFactory;
        public IConsumer<string, string> _consumer;
        public KafkaConsumer(string[] topics, string groupId, IServiceScopeFactory scopeFactory)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };
            _scopeFactory = scopeFactory;
            _consumer = new ConsumerBuilder<string, string>(config).Build();
            _consumer.Subscribe(topics);
        }
        public async Task ConsumerAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {


                    var consumerResult = _consumer.Consume(cancellationToken);
                    if (consumerResult is null) continue;

                    using var scope = _scopeFactory.CreateScope();
                    var dispatcher = scope.ServiceProvider.GetRequiredService<IEventDispatcher>();
                    using var document = JsonDocument.Parse(consumerResult.Message.Value);
                    var messageType = document.RootElement.GetProperty("messageType").GetString();
                    if (string.IsNullOrEmpty(messageType))
                    {
                        throw new Exception("Miss messageType");
                    }
                    await dispatcher.DispatcherAsync(messageType, consumerResult.Message.Value, cancellationToken);
                    _consumer.Commit(consumerResult);

                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                LogException.LogToFile("Kafka consumer is stopping");
                throw;
            }
            finally
            {
                _consumer.Close();
                _consumer.Dispose();
            }

        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(async () =>
            {
                await ConsumerAsync(stoppingToken);
            }, stoppingToken);
        }
    }
}
