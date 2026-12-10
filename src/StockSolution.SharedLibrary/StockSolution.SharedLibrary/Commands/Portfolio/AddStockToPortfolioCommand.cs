using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SharedLibrary.Commands.Porfolio
{
    public record AddStockToPortfolioCommand(
     Guid OrderId,
     Guid UserId,
     string Symbol,
     decimal Quantity,
     decimal Price
 );
}
