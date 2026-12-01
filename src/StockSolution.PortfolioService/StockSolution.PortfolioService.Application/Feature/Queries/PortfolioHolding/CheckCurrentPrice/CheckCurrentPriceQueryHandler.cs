using MediatR;
using StockSolution.PortfolioService.Application.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioHolding.CheckCurrentPrice
{
    public class CheckCurrentPriceQueryHandler(IPortfolioHoldingRepository portfolioHoldingRepository) : IRequestHandler<CheckCurrentPriceQuery, ReponseResult<decimal>>
    {
        public async Task<ReponseResult<decimal>> Handle(CheckCurrentPriceQuery request, CancellationToken cancellationToken)
        {
            var result = await portfolioHoldingRepository.CheckCurrentPrice(request.Symbol);
            if (result <= 0) return new ReponseError<decimal>("Symbol not found");
            return new ReponseSuccess<decimal>(result);
        }
    }
}
