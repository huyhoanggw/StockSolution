using StockSolution.OrderService.Domain.Entities;
using StockSolution.SharedLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Application.IRepository
{
    public interface IOrderRepository : IGenericInterface<Order>
    {
        public Task<IEnumerable<Order>> GetOrdersByPortfolioId(Guid portfolioId);
        public Task<IEnumerable<Order>> GetOrdersCanceledByPortfolioId(Guid portfolioId);
    }
}
