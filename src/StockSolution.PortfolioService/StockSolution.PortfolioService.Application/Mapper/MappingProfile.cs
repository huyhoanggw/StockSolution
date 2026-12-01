using AutoMapper;
using StockSolution.PortfolioService.Contracts.Dtos.Portfolio;
using StockSolution.PortfolioService.Contracts.Dtos.PortfolioTransaction;
using StockSolution.PortfolioService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.PortfolioService.Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Portfolio, PortfolioDto>().ReverseMap();
            CreateMap<IEnumerable<PortfolioTransaction>, IEnumerable<PortfolioTransactionDto>>().ReverseMap();

        }
    }
}
