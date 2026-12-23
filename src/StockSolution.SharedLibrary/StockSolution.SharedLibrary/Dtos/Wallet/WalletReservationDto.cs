using StockSolution.SharedLibrary.Dtos.Wallet.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.SharedLibrary.Dtos.Wallet
{
    public class WalletReservationDto
    {
        public Guid WalletId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        //public DateTime? CompletedAt { get; set; }
        public ReservationStatusDto Status { get; set; }
    }
}
