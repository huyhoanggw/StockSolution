using MediatR;
using StockSolution.SharedLibrary.Dtos.Order;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Commands.Order.Create
{
    public class CreateOrderCommand : IRequest<ReponseResult<CreateOrderDto>>
    {
        public Guid PortfolioId { get; set; }
        public int Quantity { get; set; }
        public string Symbol { get; set; }
        public decimal AveragePrice { get; set; }
        public OrderTypesDto OrderType { get; set; }
    }
}
