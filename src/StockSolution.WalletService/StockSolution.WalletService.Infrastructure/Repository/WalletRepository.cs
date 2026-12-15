using Microsoft.EntityFrameworkCore;
using StockSolution.SharedLibrary.BaseRepository;
using StockSolution.WalletService.Application.Abtractions.IRepositories;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Infrastructure.Repository
{
    public class WalletRepository : BaseRepositoryForSQL<Wallet>, IWalletRepository
    {
        private readonly DbContext _dbcontext;

        public WalletRepository(DbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<bool> DepositBalance(decimal Price, Guid Id)
        {
            var existWallet = await _dbcontext.Set<Wallet>().FirstOrDefaultAsync(x => x.Id == Id);
            if (existWallet is null) return false;
            existWallet.AvailableBalance += Price;
            return true;
        }

        public async Task<Wallet> GetByUserId(Guid userId)
        {
            return await _dbcontext.Set<Wallet>().FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task<bool> RealeaseBalance(Guid Id)
        {
            var existWallet = await _dbcontext.Set<Wallet>().FirstOrDefaultAsync(x => x.Id == Id);
            if (existWallet is null) return false;
            existWallet.AvailableBalance += existWallet.ReservedBalance;
            existWallet.ReservedBalance = 0;
            return true;
        }
    }
}
