using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SqlServer.BaseOutbox
{
    public class BaseInboxMessage
    {
        public Guid Id { get; set; }
        public string Consumer { get; set; }
        public DateTime ProcessAt { get; set; }
    }
}
