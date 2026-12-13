using StockSolution.OrderService.Application.Abstractions.PortfolioServiceGrpc;
using StockSolution.PortfolioService.Infrastructure.Grpc.Protos;
using StockSolution.SharedLibrary.Reponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StockSolution.PortfolioService.Infrastructure.Grpc.Protos.PortfolioServiceGrpc;

namespace StockSolution.OrderService.Infrastructure.Grpc.Client.Service
{
    public class PortfolioServiceGrpc(PortfolioServiceGrpcClient client) : IPortfolioServiceGrpc
    {
        public async Task<bool> CheckExistPortfolioByIdAndUserIdAsync(Guid portfolioId, Guid userId)
        {
            var request = new GetPortfolioByUserIdAndPortfolioIdRequest() { PortfolioId = portfolioId.ToString(), UserId = userId.ToString() };
            var response = await client.GetPortfolioByUserIdAndPortfolioIdAsync(request);
            if (response.IsFound == false) return false;
            if (response.Portfolio.PortfolioId != portfolioId.ToString() || response.Portfolio.UserId != userId.ToString()) return false;
            return true;
        }
    }
}
