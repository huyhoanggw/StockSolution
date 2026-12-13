using MediatR;
using Microsoft.AspNetCore.Http;
using StockSolution.OrderService.Application.Abstractions.PortfolioServiceGrpc;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Commands.Order.Create
{
    public class CreateOrderCommandHandler(IOrderRepository orderRepository,
        IUnitOfWork unitOfwork, IHttpContextAccessor httpcontextAccessor, IPortfolioServiceGrpc portfolioGrpc) : IRequestHandler<CreateOrderCommand, ReponseResult<CreateOrderDto>>
    {
        public async Task<ReponseResult<CreateOrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var userId = httpcontextAccessor.HttpContext.User?.FindFirst("uid")?.Value ?? httpcontextAccessor.HttpContext.User?.FindFirst("sub")?.Value
              ?? httpcontextAccessor.HttpContext.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var existPortfolio = await portfolioGrpc.CheckExistPortfolioByIdAndUserIdAsync(request.PortfolioId, Guid.Parse(userId));
            if (!existPortfolio)
            {
                return new ReponseError<CreateOrderDto>("Portfolio not found");
            }
            var order = new StockSolution.OrderService.Domain.Entities.Order
            {
                UserId = Guid.TryParse(userId, out var parsedUserId) ? parsedUserId : Guid.Empty,
                PortfolioId = request.PortfolioId,
                Quantity = request.Quantity,
                Symbol = request.Symbol,
                AveragePrice = request.AveragePrice,
                OrderType = (StockSolution.OrderService.Domain.Enums.OrderType)request.OrderType,
                Status = Domain.Enums.OrderStatus.Pending
            };
            await orderRepository.CreateAsync(order);
            var responseDto = new CreateOrderDto
            {
                PortfolioId = order.PortfolioId,

                UserId = userId is not null ? Guid.Parse(userId) : Guid.Empty,
                Quantity = order.Quantity,
                Symbol = order.Symbol,
                AveragePrice = order.AveragePrice,
                OrderType = (OrderTypesDto)order.OrderType,
                Status = (OrderStatusDto)order.Status
            };
            var result = await unitOfwork.SavechangeAsync();

            return result > 0 ? new ReponseSuccess<CreateOrderDto>(responseDto, "Order created successfully.") : new ReponseError<CreateOrderDto>("Failed to create order.");
        }
    }
}
