using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.SharedLibrary.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Commands.Wallet.Deposit
{
    public class DepositWalletCommandHandler(IWalletRepository walletRepository, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : IRequestHandler<DepositWalletCommand, ReponseResult<bool>>
    {
        public async Task<ReponseResult<bool>> Handle(DepositWalletCommand request, CancellationToken cancellationToken)
        {
            var userId = httpContextAccessor.HttpContext.User?.FindFirst("uid")?.Value ?? httpContextAccessor.HttpContext.User?.FindFirst("sub")?.Value
                ?? httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return new ReponseError<bool>("UserId not found");
            var existWallet = await walletRepository.GetByAsync(x => x.Id == request.WalletId && x.UserId == Guid.Parse(userId));
            if (existWallet is null) return new ReponseError<bool>("Wallet not found");
            await walletRepository.DepositBalance(request.Price, existWallet.Id);
            await unitOfWork.SavechangeAsync();
            return new ReponseSuccess<bool>("Deposit success");

        }
    }
}
