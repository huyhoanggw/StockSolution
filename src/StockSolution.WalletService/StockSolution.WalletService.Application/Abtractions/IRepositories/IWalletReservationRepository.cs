using StockSolution.SharedLibrary.Interfaces;
using StockSolution.WalletService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Application.Abtractions.IRepositories
{
    public interface IWalletReservationRepository : IGenericInterface<WalletTransaction>
    {
        public Task<List<WalletTransaction>> GetWalletReservationByWalletIdAsync(Guid WalletId);
    }
}
