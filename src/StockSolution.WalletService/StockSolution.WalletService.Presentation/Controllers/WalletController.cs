using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSolution.WalletService.Application.Feature.Commands.Wallet.Create;
using StockSolution.WalletService.Application.Feature.Commands.Wallet.Deposit;
using StockSolution.WalletService.Application.Feature.Queries.Wallet.GetWalletByUserId;

namespace StockSolution.WalletService.Presentation.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize]
    public class WalletController(Mediator _mediator) : Controller
    {
        [HttpPost]
        public async Task<IActionResult> CreateWallet()
        {
            var response = await _mediator.Send(new CreateWalletCommand() { });
            return response.Flag == true ? Ok(response) : BadRequest();
        }
        [HttpPatch("{price}")]
        public async Task<IActionResult> DepositWallet([FromRoute] decimal Price)
        {
            var response = await _mediator.Send(new DepositWalletCommand() { Price = Price });
            return response.Flag == true ? Ok(response) : BadRequest();
        }
        [HttpGet]
        public async Task<IActionResult> GetByUserId()
        {
            var response = await _mediator.Send(new GetWalletByUserIdQuery() { });
            return response.Flag == true ? Ok(response) : BadRequest();
        }
    }
}
