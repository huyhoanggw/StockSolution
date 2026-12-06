using Microsoft.EntityFrameworkCore;
using StockSolution.Orchestration.Application.IRepositories;
using StockSolution.Orchestration.Domain.Entities;
using StockSolution.SharedLibrary.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Infrastructure.Repository
{
    public class StockSagaRepository : BaseRepositoryForSQL<StockSaga>, IStockSagaRepository
    {
        private readonly DbContext _dbcontext;

        public StockSagaRepository(DbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<StockSaga> GetByOrderIdAsync(Guid orderId)
        {
            return await _dbcontext.Set<StockSaga>().AsNoTracking().FirstOrDefaultAsync(x => x.OrderId == orderId);
        }
    }
}
