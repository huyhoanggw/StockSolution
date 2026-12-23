using MediatR;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Queries.WalletTransaction.GetWalletTransactionByWalletId
{
    public class GetWalletTransactionByWalletIdQuery : IRequest<ReponseResult<List<WalletTransactionDto>>>
    {
        public Guid WalletId { get; set; }
    }
}
