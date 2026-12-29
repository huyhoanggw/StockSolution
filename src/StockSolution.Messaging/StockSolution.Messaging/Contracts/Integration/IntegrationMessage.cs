using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Integration
{
    public class IntegrationMessage<T>
    {
        public Guid MessageId { get; set; }

        public Guid SagaId { get; set; }

        public Guid CorrelationId { get; set; }

        public string MessageType { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public T Data { get; set; } = default!;
    }
}
