using Confluent.Kafka;
using StockSolution.Messaging.Contracts.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Abstractions
{
    public interface IEventHandler<T>
    {
        Task HandleAsync(IntegrationMessage<T> integration, CancellationToken cancellationToken);

    }
}
