using StockSolution.SharedLibrary.MongoDB;
using StockSolution.WalletService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Domain.Entities
{
    public class WalletReservation : SqlServer.BaseEntity
    {
        public Guid WalletId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime? CompletedAt { get; set; }
        public Wallet Wallet { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
