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

namespace StockSolution.OrderService.Application.Feature.Queries.Order.GetByPortfolioId
{
    public class GetOrdersByPortfolioIdQueryHandler(IOrderRepository orderRepsitory, IHttpContextAccessor httpContextAcessor) : IRequestHandler<GetOrdersByPortfolioIdQuery, ReponseResult<List<OrderDto>>>
    {
        public async Task<ReponseResult<List<OrderDto>>> Handle(GetOrdersByPortfolioIdQuery request, CancellationToken cancellationToken)
        {
            var orders = await orderRepsitory.GetOrdersByPortfolioId(request.PortfolioId);
            var userId = httpContextAcessor.HttpContext.User?.FindFirst("uid")?.Value ?? httpContextAcessor.HttpContext.User?.FindFirst("sub")?.Value
              ?? httpContextAcessor.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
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
            return new ReponseSuccess<List<OrderDto>>(orderDtos, "Get Orders by portfolio ID Successfuly");
        }
    }
}
