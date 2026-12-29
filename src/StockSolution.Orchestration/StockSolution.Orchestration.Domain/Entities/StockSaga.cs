using StockSolution.Orchestration.Domain.Enums;
using StockSolution.SharedLibrary.SqlServer;
using StockSolution.SqlServer.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Domain.Entities
{
    public class StockSaga : BaseEntity
    {

        public Guid OrderId { get; set; } // => key kafka 

        public Guid UserId { get; set; }

        public TradingSagaStatus Status { get; set; }

        public string? FailureReason { get; set; }


        public DateTime UpdatedAt { get; set; }
    }
}
