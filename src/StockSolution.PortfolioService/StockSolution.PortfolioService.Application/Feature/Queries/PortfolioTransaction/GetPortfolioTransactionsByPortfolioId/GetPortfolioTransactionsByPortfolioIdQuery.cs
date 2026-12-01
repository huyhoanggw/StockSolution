using MediatR;
using StockSolution.PortfolioService.Contracts.Dtos.PortfolioTransaction;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.PortfolioTransaction.GetPortfolioTransactionByUserId
{
    public class GetPortfolioTransactionsByPortfolioIdQuery : IRequest<ReponseResult<IEnumerable<PortfolioTransactionDto>>>
    {
        public Guid PortfolioId { get; set; }
    }
}
