using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.SharedLibrary.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Commands.Order.Remove
{
    public class CancelOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor) : IRequestHandler<CancelOrderCommand, ReponseResult<bool>>
    {
        public async Task<ReponseResult<bool>> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = httpContextAccessor.HttpContext.User?.FindFirst("uid")?.Value ?? httpContextAccessor.HttpContext.User?.FindFirst("sub")?.Value
              ?? httpContextAccessor.HttpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var existOrder = await orderRepository.FindByIdAsync(request.OrderId);
            if (existOrder == null)
            {
                return new ReponseError<bool>("Order not found");

            }
            if (userId is null || existOrder.UserId.ToString() != userId)
            {
                return new ReponseError<bool>("User not found");
            }
            existOrder.Status = Domain.Enums.OrderStatus.Canceled;
            existOrder.UpdatedAt = DateTime.UtcNow;
            await unitOfWork.SavechangeAsync();
            return new ReponseSuccess<bool>("Order canceled successfully");
        }
    }
}
