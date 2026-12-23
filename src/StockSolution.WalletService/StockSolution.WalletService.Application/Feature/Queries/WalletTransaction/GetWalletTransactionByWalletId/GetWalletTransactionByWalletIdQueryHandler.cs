using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Dtos.Wallet.Enums;
using StockSolution.SharedLibrary.Reponse;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Feature.Queries.WalletTransaction.GetWalletTransactionByWalletId
{
    public class GetWalletTransactionByWalletIdQueryHandler(IWalletTransactionRepository walletTransactionRepository, IHttpContextAccessor httpContextAccessor) : IRequestHandler<GetWalletTransactionByWalletIdQuery, ReponseResult<List<WalletTransactionDto>>>
    {
        public async Task<ReponseResult<List<WalletTransactionDto>>> Handle(GetWalletTransactionByWalletIdQuery request, CancellationToken cancellationToken)
        {
            var userId = httpContextAccessor.HttpContext.User.FindFirst("sub").Value ?? httpContextAccessor.HttpContext.User.FindFirst("uid").Value ?? httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null) return new ReponseError<List<WalletTransactionDto>>("User Id not found");
            var exist = await walletTransactionRepository.GetWalletTransactionsByWalletIdAsync(request.WalletId);
            var dtos = exist.Select(x => new WalletTransactionDto()
            { OrderId = x.OrderId, WalletId = x.WalletId, Amount = x.Amount, Type = (TransactionTypeDto)x.Type, Status = (TransactionStatusDto)x.Status }).ToList();
            return new ReponseSuccess<List<WalletTransactionDto>>(dtos, "get wallet transactions success");
        }
    }
}
