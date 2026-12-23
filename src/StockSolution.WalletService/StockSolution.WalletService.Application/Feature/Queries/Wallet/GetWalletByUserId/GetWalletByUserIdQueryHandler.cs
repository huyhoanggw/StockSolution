using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Reponse;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Queries.Wallet.GetWalletByUserId
{
    public class GetWalletByUserIdQueryHandler(IWalletRepository walletRepository, IHttpContextAccessor httpContextAccessor) : IRequestHandler<GetWalletByUserIdQuery, ReponseResult<WalletDto>>
    {
        public async Task<ReponseResult<WalletDto>> Handle(GetWalletByUserIdQuery request, CancellationToken cancellationToken)
        {
            var userId = httpContextAccessor.HttpContext.User?.FindFirst("uid")?.Value ?? httpContextAccessor.HttpContext.User?.FindFirst("sub")?.Value
               ?? httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existWallet = await walletRepository.GetByUserId(Guid.Parse(userId));
            if (existWallet is null) return new ReponseError<WalletDto>("Wallet ID not found");
            return new ReponseSuccess<WalletDto>(new WalletDto() { AvailableBalance = existWallet.AvailableBalance, ReservedBalance = existWallet.ReservedBalance, UserId = existWallet.UserId }, "Get wallet by userId successfuly");


        }
    }
}
