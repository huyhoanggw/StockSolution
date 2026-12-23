using MediatR;
using Microsoft.AspNetCore.Http.Timeouts;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Commands.Wallet.Deposit
{
    public class DepositWalletCommand : IRequest<ReponseResult<bool>>
    {
        public decimal Price { get; set; }
        public Guid WalletId { get; set; }
    }
}
