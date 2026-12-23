using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSolution.WalletService.Application.Feature.Queries.WalletReservation.GetWalletTransactionsByUserId;
using StockSolution.WalletService.Application.Feature.Queries.WalletTransaction.GetWalletTransactionByWalletId;

namespace StockSolution.WalletService.Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("/api/[controller]")]
    public class WalletReservationController(IMediator mediator) : Controller
    {
        [HttpGet("{walletId}")]
        public async Task<IActionResult> GetWalletTransactionsByWalletId([FromRoute] Guid walletId)
        {
            var response = await mediator.Send(new GetWalletRevservationsByWalletIdQuery() { WalletId = walletId });
            return response.Flag == true ? Ok(response) : NotFound();
        }
    }
}
