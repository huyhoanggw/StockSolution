using MediatR;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Queries.Order.GetOrderById
{
    public class GetOrderByIdQuery : IRequest<ReponseResult<OrderDto>>
    {
        public Guid OrderId { get; set; }
    }
}
