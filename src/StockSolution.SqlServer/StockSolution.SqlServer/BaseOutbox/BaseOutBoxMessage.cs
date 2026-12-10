using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SqlServer.BaseOutbox
{
    public class BaseOutBoxMessage
    {
        public Guid Id { get; set; }
        public string Payload { get; set; } = null!;
        public string Topic { get; set; } = null!;
        public string Type { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedAt { get; set; }

        public string? Error { get; set; }

    }
}
