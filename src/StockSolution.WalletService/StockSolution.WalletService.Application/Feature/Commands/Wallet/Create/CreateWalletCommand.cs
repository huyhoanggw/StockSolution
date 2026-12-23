using MediatR;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Commands.Wallet.Create
{
    public class CreateWalletCommand : IRequest<ReponseResult<WalletDto>>
    {

    }
}
