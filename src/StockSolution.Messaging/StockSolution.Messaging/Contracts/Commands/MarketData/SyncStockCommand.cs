using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Commands.MarketData
{
    public class SyncStockCommand
    {
        public string Symbol { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string Exchange { get; set; } = null!;
    }
}
