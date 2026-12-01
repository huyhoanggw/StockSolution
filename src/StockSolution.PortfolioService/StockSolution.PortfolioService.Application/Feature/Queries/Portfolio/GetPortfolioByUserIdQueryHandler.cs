using AutoMapper;
using MediatR;
using StockSolution.PortfolioService.Application.Interfaces;
using StockSolution.PortfolioService.Contracts.Dtos.Portfolio;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.Portfolio
{
    public class GetPortfolioByUserIdQueryHandler(IPortfolioRepository repository, IMapper mapper) : IRequestHandler<GetPortfolioByUserIdQuery, ReponseResult<PortfolioDto>>
    {
        public async Task<ReponseResult<PortfolioDto>> Handle(GetPortfolioByUserIdQuery request, CancellationToken cancellationToken)
        {
            var existPortfolio = await repository.GetPortfoliosByUserId(request.UserId);
            var result = mapper.Map<PortfolioDto>(existPortfolio);
            return new ReponseSuccess<PortfolioDto>(result, "Get Portfolio by userID successfully");
        }
    }
}
