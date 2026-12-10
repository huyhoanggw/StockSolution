using Microsoft.EntityFrameworkCore;
using StockSolution.OrderService.Application.IRepository;
using StockSolution.OrderService.Domain.Entities;
using StockSolution.SharedLibrary.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Infrastructure.Repositories
{
    public class OrderRepository : BaseRepositoryForSQL<Order>, IOrderRepository
    {
        private readonly DbContext _dbcontext;

        public OrderRepository(DbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Order>> GetOrdersByPortfolioId(Guid portfolioId)
        {
            return await _dbcontext.Set<Order>().Where(x => x.PortfolioId == portfolioId).ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersCanceledByPortfolioId(Guid portfolioId)
        {
            return await _dbcontext.Set<Order>().Where(x => x.PortfolioId == portfolioId && x.Status == Domain.Enums.OrderStatus.Canceled).ToListAsync();
        }
    }
}
