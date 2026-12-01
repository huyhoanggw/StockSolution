using Grpc.Core;
using StockSolution.MarketDataService.Application.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.MarketDataService.Infrastructure.Protos.Services
{
    public class MarketDataGrpcService : MarketDataService.MarketDataServiceBase
    {
        private readonly IStockPriceRepository _stockPriceRepository;

        public MarketDataGrpcService(
            IStockPriceRepository stockPriceRepository)
        {
            _stockPriceRepository = stockPriceRepository;
        }

        public override async Task<GetStockPriceReponse>
            GetLatestStockPriceBySymbolAsync(
                GetStockPriceRequest request,
                ServerCallContext context)
        {
            var stockPrice = await _stockPriceRepository
                .GetLatestStockPriceBySymbolAsync(
                    request.Symbol
                    );

            if (stockPrice == null)
            {
                return new GetStockPriceReponse
                {
                    IsFound = false
                };
            }

            return new GetStockPriceReponse
            {
                IsFound = true,
                Stock = new StockInfo
                {
                    Symbol = stockPrice.Symbol,
                    Price = (double)stockPrice.LastPrice,
                }
            };
        }
    }
}


