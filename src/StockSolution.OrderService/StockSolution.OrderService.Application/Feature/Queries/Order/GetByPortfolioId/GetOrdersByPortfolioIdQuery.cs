using MediatR;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Queries.Order.GetByPortfolioId
{
    public class GetOrdersByPortfolioIdQuery : IRequest<ReponseResult<List<OrderDto>>>
    {
        public Guid PortfolioId { get; set; }
    }
}
