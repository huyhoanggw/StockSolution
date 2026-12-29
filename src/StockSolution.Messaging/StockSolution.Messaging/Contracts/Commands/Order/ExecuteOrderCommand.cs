using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Commands.Order
{
    public record ExecuteOrderCommand(
      Guid OrderId
  );
}
