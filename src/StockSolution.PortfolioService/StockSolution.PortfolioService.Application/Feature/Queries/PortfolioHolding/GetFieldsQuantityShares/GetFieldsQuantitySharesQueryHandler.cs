using AutoMapper;
using MediatR;
using StockSolution.PortfolioService.Application.Interfaces;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioHolding.GetFieldsQuantityShares
{
    public class GetFieldsQuantitySharesQueryHandler(IPortfolioHoldingRepository portfolioHoldingRepository) : IRequestHandler<GetFieldsQuantitySharesQuery, ReponseResult<decimal>>
    {
        public async Task<ReponseResult<decimal>> Handle(GetFieldsQuantitySharesQuery request, CancellationToken cancellationToken)
        {
            var existPortfolioHolding = await portfolioHoldingRepository.GetPortfolioHoldingsByPortfolioId(request.Id);
            if (existPortfolioHolding == null) return new ReponseError<decimal>(-1, "Portfolio Holding not found");
            var result = await portfolioHoldingRepository.GetFieldsQuantityShares(request.Id);
            if (result <= 0) return new ReponseError<decimal>(result, "No shares found for the given portfolio");
            return new ReponseSuccess<decimal>(result, "Shares found successfully");
        }
    }
}
