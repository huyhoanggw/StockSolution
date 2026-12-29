using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Abstractions
{
    public interface IEventDispatcher
    {
        Task DispatcherAsync(string messageType, string payload, CancellationToken token);
    }
}
