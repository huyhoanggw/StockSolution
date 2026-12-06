using StockSolution.Orchestration.Domain.Entities;
using StockSolution.SharedLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Application.IRepositories
{
    public interface IStockSagaRepository : IGenericInterface<StockSaga>
    {
        Task<StockSaga> GetByOrderIdAsync(Guid orderId);
    }
}
