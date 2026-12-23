using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.SharedLibrary.Dtos.Wallet;
using StockSolution.SharedLibrary.Dtos.Wallet.Enums;
using StockSolution.SharedLibrary.Reponse;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace StockSolution.WalletService.Application.Feature.Queries.WalletReservation.GetWalletTransactionsByUserId
{
    public class GetWalletRevservationsByWalletIdQueryHandler(IWalletReservationRepository walletReservationsRepository, IHttpContextAccessor httpContextAccessor) : IRequestHandler<GetWalletRevservationsByWalletIdQuery, ReponseResult<List<WalletReservationDto>>>
    {
        public async Task<ReponseResult<List<WalletReservationDto>>> Handle(GetWalletRevservationsByWalletIdQuery request, CancellationToken cancellationToken)
        {
            var userId = httpContextAccessor.HttpContext.User.FindFirst("sub").Value ?? httpContextAccessor.HttpContext.User.FindFirst("uid").Value ?? httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null) return new ReponseError<List<WalletReservationDto>>("User Id not found");
            var exist = await walletReservationsRepository.GetWalletReservationByWalletIdAsync(request.WalletId);
            var dtos = exist.Select(x => new WalletReservationDto()
            { OrderId = x.OrderId, WalletId = x.WalletId, Amount = x.Amount, Status = (ReservationStatusDto)x.Status }).ToList();
            return new ReponseSuccess<List<WalletReservationDto>>(dtos, "get wallet reservations success");

        }
    }
}
