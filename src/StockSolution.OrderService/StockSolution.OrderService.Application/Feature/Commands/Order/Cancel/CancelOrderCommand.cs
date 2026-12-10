using MediatR;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Feature.Commands.Order.Remove
{
    public class CancelOrderCommand : IRequest<ReponseResult<bool>>
    {
        public Guid OrderId { get; set; }
    }
}
