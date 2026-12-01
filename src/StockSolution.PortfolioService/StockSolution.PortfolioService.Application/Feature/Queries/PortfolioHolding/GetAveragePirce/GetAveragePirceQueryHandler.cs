using MediatR;
using StockSolution.PortfolioService.Application.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioHolding.GetAveragePirce
{
    public class GetAveragePirceQueryHandler(IPortfolioHoldingRepository portfolioHoldingRepository) : IRequestHandler<GetAveragePirceQuery, ReponseResult<decimal>>
    {
        public async Task<ReponseResult<decimal>> Handle(GetAveragePirceQuery request, CancellationToken cancellationToken)
        {
            var existPortfolioHolding = await portfolioHoldingRepository.GetPortfolioHoldingsByPortfolioId(request.Id);
            if (existPortfolioHolding is null) return new ReponseError<decimal>(-1, "Portfolio Holding not found");
            var result = await portfolioHoldingRepository.GetAveragePirce(request.Id);
            if (result <= 0) return new ReponseError<decimal>(result, "No average price found for the given portfolio");
            return new ReponseSuccess<decimal>(result, "Average price found successfully");
        }
    }
}
