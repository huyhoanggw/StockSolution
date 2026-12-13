using MediatR;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Queries.Order.GetOrderById
{
    public class GetOrderByIdQueryHandler(IOrderRepository orderRepository) : IRequestHandler<GetOrderByIdQuery, ReponseResult<OrderDto>>
    {
        public async Task<ReponseResult<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await orderRepository.FindByIdAsync(request.OrderId);
            return result == null ? new ReponseError<OrderDto>("Order not found") : new ReponseSuccess<OrderDto>(new OrderDto
            {
                Id = result.Id,
                PortfolioId = result.PortfolioId,
                Symbol = result.Symbol,
                Quantity = result.Quantity,
                AveragePrice = result.AveragePrice,
                OrderType = (OrderTypesDto)result.OrderType,
                Status = (OrderStatusDto)result.Status
            }, "Get Order by ID Successfuly");
        }
    }
}
