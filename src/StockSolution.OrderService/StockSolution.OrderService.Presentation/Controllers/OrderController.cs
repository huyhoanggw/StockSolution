using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSolution.OrderService.Application.Feature.Commands.Order.Create;
using StockSolution.OrderService.Application.Feature.Commands.Order.Remove;
using StockSolution.OrderService.Application.Feature.Commands.Order.Update;
using StockSolution.OrderService.Application.Feature.Queries.Order.GetByPortfolioId;
using StockSolution.OrderService.Application.Feature.Queries.Order.GetOrderById;
using StockSolution.OrderService.Application.Feature.Queries.Order.GetOrdersCancel;

namespace StockSolution.OrderService.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController(IMediator _mediatr) : Controller
    {
        [HttpPost]
        public async Task<IActionResult> CreateOrderAsync([FromBody] CreateOrderCommand request)
        {
            var response = await _mediatr.Send(request);
            return response.Flag == true ? Ok(response) : NotFound(response);
        }


        [HttpPut]
        public async Task<IActionResult> UpdateOrderAsync([FromBody] UpdateOrderCommand request)
        {
            var response = await _mediatr.Send(request);
            return response.Flag == true ? Ok(response) : NotFound(response);
        }
        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> CancelOrderAsync([FromQuery] Guid id)
        {
            var response = await _mediatr.Send(new CancelOrderCommand() { OrderId = id });
            return response.Flag == true ? Ok(response) : NotFound(response);
        }
        [HttpGet("orders-canceled/{portfolioId}")]
        public async Task<IActionResult> GetCancelledOrdersAsync([FromRoute] Guid portfolioId)
        {
            var response = await _mediatr.Send(new GetOrdersCancelByPortfolioIdQuery() { PortfolioId = portfolioId });
            return response.Flag == true ? Ok(response) : NotFound(response);
        }
        [HttpGet("orders/{portfolioId}")]
        public async Task<IActionResult> GetOrdersByPortfolioIdAsync([FromRoute] Guid portfolioId)
        {
            var response = await _mediatr.Send(new GetOrdersByPortfolioIdQuery() { PortfolioId = portfolioId });
            return response.Flag == true ? Ok(response) : NotFound(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderByIdAsync([FromRoute] Guid id)
        {
            var response = await _mediatr.Send(new GetOrderByIdQuery() { OrderId = id });
            return response.Flag == true ? Ok(response) : NotFound(response);
        }
    }
}
