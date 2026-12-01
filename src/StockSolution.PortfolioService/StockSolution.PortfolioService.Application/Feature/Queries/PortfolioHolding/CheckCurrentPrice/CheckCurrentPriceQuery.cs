using MediatR;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioHolding.CheckCurrentPrice
{
    public class CheckCurrentPriceQuery : IRequest<ReponseResult<decimal>>
    {
        public string Symbol { get; set; }
    }
}
