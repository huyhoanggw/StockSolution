using AutoMapper;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using StockSolution.PortfolioService.Application.Feature.Queries.PortfolioTransaction.GetPortfolioTransactionByUserId;
using StockSolution.PortfolioService.Application.Interfaces;
using StockSolution.PortfolioService.Contracts.Dtos.PortfolioTransaction;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioTransaction.GetPortfolioTransactionsByPortfolioId
{
    public class GetPortfolioTransactionsByPortfolioIdQueryHandler(IPortfolioTransactionRepository portfolioTransactionRepository, IMapper mapper) : IRequestHandler<GetPortfolioTransactionsByPortfolioIdQuery, ReponseResult<IEnumerable<PortfolioTransactionDto>>>
    {
        public async Task<ReponseResult<IEnumerable<PortfolioTransactionDto>>> Handle(GetPortfolioTransactionsByPortfolioIdQuery request, CancellationToken cancellationToken)
        {
            var existPortfolioTransaction = await portfolioTransactionRepository.GetPortfolioTransactionsByPortfolioId(request.PortfolioId);
            if (!existPortfolioTransaction.Any()) return new ReponseError<IEnumerable<PortfolioTransactionDto>>("No transactions found for the given portfolio ID.");
            var result = mapper.Map<IEnumerable<PortfolioTransactionDto>>(existPortfolioTransaction);
            return new ReponseSuccess<IEnumerable<PortfolioTransactionDto>>(result, "Get Portfolio transactions successfully.");
        }
    }
}
