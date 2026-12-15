using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.WalletService.Infrastructure.Database.Factory
{
    public class WalletDbContextFactory : IDesignTimeDbContextFactory<WalletDbContext>
    {
        public WalletDbContext CreateDbContext(string[] args)
        {
            var currentDic = Directory.GetCurrentDirectory();
            var fullpath = Path.GetFullPath("../StockSolution.WalletService.Presentation/appsettings.json", currentDic);
            var config = new ConfigurationBuilder().AddJsonFile(fullpath).AddUserSecrets("a8a4dba5-86c9-4e72-bed7-93871527e5b1").Build();
            var option = new DbContextOptionsBuilder();
            option.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            return new WalletDbContext(option.Options);
        }
    }
}
