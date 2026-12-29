using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Commands.Portfolio
{
    public record AddStockToPortfolioCommand(
     Guid OrderId,
     Guid UserId,
     string Symbol,
     decimal Quantity,
     decimal Price
 );
}
