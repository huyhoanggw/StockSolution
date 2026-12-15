using StockSolution.SharedLibrary.Interfaces;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Abtractions.IRepositories
{
    public interface IWalletRepository : IGenericInterface<Wallet>
    {
        public Task<bool> DepositBalance(decimal Price, Guid Id);
        public Task<bool> RealeaseBalance(Guid Id);
        public Task<Wallet> GetByUserId(Guid userId);

    }
}
