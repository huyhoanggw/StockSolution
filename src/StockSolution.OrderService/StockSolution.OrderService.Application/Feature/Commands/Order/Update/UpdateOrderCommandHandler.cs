using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Commands.Order.Update
{
    public class UpdateOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfwork, IHttpContextAccessor httpcontext) : IRequestHandler<UpdateOrderCommand, ReponseResult<UpdateOrderDto>>
    {
        public async Task<ReponseResult<UpdateOrderDto>> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var existOrder = await orderRepository.FindByIdAsync(request.OrderId);
            var PortfolioId = await orderRepository.GetByAsync(x => x.PortfolioId.Equals(request.PortfolioId) && x.Id.Equals(request.OrderId));
            var userId = httpcontext.HttpContext.User?.FindFirst("uid")?.Value ?? httpcontext.HttpContext.User?.FindFirst("sub")?.Value
              ?? httpcontext.HttpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (PortfolioId == null)
            {
                return new ReponseError<UpdateOrderDto>("Order not found in the specified portfolio.");
            }
            if (existOrder == null)
            {
                return new ReponseError<UpdateOrderDto>("Order not found.");
            }
            if (userId is null || existOrder.UserId.ToString() != userId)
            {
                return new ReponseError<UpdateOrderDto>("User not found.");
            }
            existOrder.AveragePrice = request.AveragePrice;
            existOrder.Quantity = request.Quantity;
            existOrder.UpdatedAt = DateTime.UtcNow;

            var result = await unitOfwork.SavechangeAsync(cancellationToken);
            return result > 0 ? new ReponseSuccess<UpdateOrderDto>(new UpdateOrderDto
            {
                PortfolioId = existOrder.PortfolioId,
                Quantity = existOrder.Quantity,
                UserId = Guid.TryParse(userId, out var parsedUserId) ? parsedUserId : Guid.Empty,
                Symbol = existOrder.Symbol,
                AveragePrice = existOrder.AveragePrice,
                OrderType = (OrderTypesDto)existOrder.OrderType
            }, "Order updated successfully.") : new ReponseError<UpdateOrderDto>("Failed to update order.");
        }
    }
}
