using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grpc.Core;
using StockSolution.PortfolioService.Application.Interfaces;
using StockSolution.PortfolioService.Infrastructure.Grpc.Protos;
namespace StockSolution.PortfolioService.Infrastructure.Grpc.Service
{
    public class GetPortfolioByUserIdGrpc : PortfolioServiceGrpc.PortfolioServiceGrpcBase
    {
        private readonly IPortfolioRepository _portfolioRepository;
        public GetPortfolioByUserIdGrpc(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }
        public override async Task<GetPortfolioByUserIdAndPortfolioIdResponse> GetPortfolioByUserIdAndPortfolioId(GetPortfolioByUserIdAndPortfolioIdRequest request, ServerCallContext context)
        {
            var portfolio = await _portfolioRepository.GetPortfolioByUserIdAndPortfolioId(Guid.Parse(request.UserId), Guid.Parse(request.PortfolioId));
            if (portfolio == null)
            {
                return new GetPortfolioByUserIdAndPortfolioIdResponse
                {
                    IsFound = false,
                };
            }
            var portfolioInfo = new PortfolioInfo
            {
                UserId = portfolio.UserId.ToString(),
                PortfolioId = portfolio.Id.ToString(),
            };
            var response = new GetPortfolioByUserIdAndPortfolioIdResponse
            {
                IsFound = true,
                Portfolio = portfolioInfo,
            };
            return response;
        }
    }
}
