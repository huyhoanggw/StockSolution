using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SharedLibrary.Dtos.Wallet
{
    public record WalletDto
    {
        public Guid UserId { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal ReservedBalance { get; set; }
        public string Currency { get; set; } = "VND";
        public DateTime UpdatedAt { get; set; }
        public List<Guid> WalletReservationId { get; set; } = new List<Guid>();

        public List<Guid> WalletTransactionId { get; set; } = new List<Guid>();
    }
}
