using StockSolution.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Domain.Entities
{
    public class Wallet : BaseEntity
    {
        public Guid UserId { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal ReservedBalance { get; set; }
        public string Currency { get; set; } = "VND";
        public byte[] RowVersion { get; set; } = [];
        public DateTime UpdatedAt { get; set; }
        public ICollection<WalletReservation> WalletReservations { get; set; } = new List<WalletReservation>();

        public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
    }
}
