using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.Abstractions.PortfolioServiceGrpc
{
    public interface IPortfolioServiceGrpc
    {
        Task<bool> CheckExistPortfolioByIdAndUserIdAsync(Guid portfolioId, Guid userId);
    }
}
