using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSolution.WalletService.Application.Feature.Queries.WalletTransaction.GetWalletTransactionByWalletId;
using System.Security.Cryptography.Xml;

namespace StockSolution.WalletService.Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("/api/[controller]")]
    public class WalletTransactionController(IMediator mediator) : Controller
    {
        [HttpGet("{walletId}")]
        public async Task<IActionResult> GetWalletTransactionsByWalletId([FromRoute] Guid walletId)
        {
            var response = await mediator.Send(new GetWalletTransactionByWalletIdQuery() { WalletId = walletId });
            return response.Flag == true ? Ok(response) : NotFound();
        }
    }
}
