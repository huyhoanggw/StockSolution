using Microsoft.EntityFrameworkCore;
using StockSolution.SharedLibrary.BaseRepository;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Infrastructure.Repository
{
    public class WalletTransactionRepository : BaseRepositoryForSQL<WalletTransaction>, IWalletTransactionRepository
    {
        private readonly DbContext _dbcontext;

        public WalletTransactionRepository(DbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<List<WalletTransaction>> GetWalletTransactionsByWalletIdAsync(Guid WalletId)
        {
            return await _dbcontext.Set<WalletTransaction>().Where(x => x.WalletId == WalletId).ToListAsync();
        }
    }
}
