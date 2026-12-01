using MediatR;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioHolding.GetAveragePirce
{
    public class GetAveragePirceQuery : IRequest<ReponseResult<decimal>>
    {
        public Guid Id { get; set; }
    }
}
