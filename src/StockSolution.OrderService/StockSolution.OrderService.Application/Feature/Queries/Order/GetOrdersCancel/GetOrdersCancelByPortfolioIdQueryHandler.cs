using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Queries.Order.GetOrdersCancel
{
    public class GetOrdersCancelByPortfolioIdQueryHandler(IOrderRepository orderRepository, IHttpContextAccessor httpContextAccessor) : IRequestHandler<GetOrdersCancelByPortfolioIdQuery, ReponseResult<List<OrderDto>>>
    {
        public async Task<ReponseResult<List<OrderDto>>> Handle(GetOrdersCancelByPortfolioIdQuery request, CancellationToken cancellationToken)
        {
            var orders = await orderRepository.GetOrdersCanceledByPortfolioId(request.PortfolioId);
            var userId = httpContextAccessor.HttpContext.User?.FindFirst("uid")?.Value ?? httpContextAccessor.HttpContext.User?.FindFirst("sub")?.Value
              ?? httpContextAccessor.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (orders.Any(x => x.UserId.ToString() != userId))
            {
                return new ReponseError<List<OrderDto>>("You are not authorized to access these orders.");
            }
            var orderDtos = orders.Select(o => new OrderDto
            {
                Id = o.Id,
                PortfolioId = o.PortfolioId,
                Symbol = o.Symbol,
                Quantity = o.Quantity,
                AveragePrice = o.AveragePrice,
                OrderType = (OrderTypesDto)o.OrderType,
                Status = (OrderStatusDto)o.Status
            }).ToList();
            return new ReponseSuccess<List<OrderDto>>(orderDtos, "Get Orders canceled by portfolio ID Successfuly");
        }
    }
}
