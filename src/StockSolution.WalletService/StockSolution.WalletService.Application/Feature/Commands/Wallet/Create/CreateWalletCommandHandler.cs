using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Commands.Wallet.Create
{
    public class CreateWalletCommandHandler(IWalletRepository walletRepository, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : IRequestHandler<CreateWalletCommand, ReponseResult<WalletDto>>
    {
        public async Task<ReponseResult<WalletDto>> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
        {
            var userId = httpContextAccessor.HttpContext.User.FindFirst("uid").Value ?? httpContextAccessor.HttpContext.User.FindFirst("sub").Value ??
                httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return new ReponseError<WalletDto>("User Id not found");
            var existWallet = walletRepository.GetByUserId(Guid.Parse(userId));
            if (existWallet is not null) return new ReponseError<WalletDto>("The user only has one account.");
            await walletRepository.CreateAsync(new Domain.Entities.Wallet() { UserId = Guid.Parse(userId), AvailableBalance = 0, ReservedBalance = 0, Id = Guid.NewGuid() });
            var result = await unitOfWork.SavechangeAsync();
            return result > 0 ? new ReponseSuccess<WalletDto>(new WalletDto() { UserId = Guid.Parse(userId), AvailableBalance = 0, ReservedBalance = 0 })
                : new ReponseError<WalletDto>("Error occurred while create wallet");
        }
    }
}
