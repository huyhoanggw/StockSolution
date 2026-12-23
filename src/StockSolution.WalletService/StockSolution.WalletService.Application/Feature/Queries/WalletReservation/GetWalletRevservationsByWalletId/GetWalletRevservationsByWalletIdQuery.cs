using MediatR;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Reponse;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Queries.WalletReservation.GetWalletTransactionsByUserId
{
    public class GetWalletRevservationsByWalletIdQuery : IRequest<ReponseResult<List<WalletReservationDto>>>
    {
        public Guid WalletId { get; set; }
    }
}
