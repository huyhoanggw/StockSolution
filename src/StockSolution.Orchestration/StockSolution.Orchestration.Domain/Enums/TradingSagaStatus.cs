using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Domain.Enums
{
    public enum TradingSagaStatus
    {
        Pending = 0,
        WaitingForWallet = 1,
        WaitingForExecution = 2,
        Completed = 3,
        Failed = 4
    }
}
