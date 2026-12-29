using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Messaging.Contracts.Events.MarketData
{
    public class StockSavedEvent
    {
        public string Symbol { get; set; }
        public bool IsSuccess { get; set }
        public string? ErrorMessage { get; set; }
    }
}
