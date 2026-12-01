using MediatR;
using StockSolution.PortfolioService.Contracts.Dtos.Portfolio;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Feature.Queries.Portfolio
{
    public class GetPortfolioByUserIdQuery : IRequest<ReponseResult<PortfolioDto>>
    {
        public Guid UserId;
    }
}
