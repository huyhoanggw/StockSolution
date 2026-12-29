using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Events.Order
{
    public record OrderCreatedEvent(
      Guid OrderId,
      Guid UserId,
      string Symbol,
      decimal Quantity,
      decimal Price
  );
}
