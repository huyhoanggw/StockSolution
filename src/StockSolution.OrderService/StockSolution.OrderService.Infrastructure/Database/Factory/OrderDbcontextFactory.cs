using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.OrderService.Infrastructure.Database.Factory
{
    public class OrderDbcontextFactory : IDesignTimeDbContextFactory<OrderDbcontext>
    {
        public OrderDbcontext CreateDbContext(string[] args)
        {
            var dicCurrent = Directory.GetCurrentDirectory();
            var fullPath = Path.GetFullPath("../StockSolution.OrderService.Presentation/appsettings.json", dicCurrent);

            var config = new ConfigurationBuilder().AddJsonFile(fullPath).AddUserSecrets("53fdc693-eb99-45a0-bc91-f6a1352f692a").Build();
            // Console.WriteLine($"fullpath: {fullPath}, dicCurrent: {dicCurrent},Connectionstring: {config.GetConnectionString("DefaultConnection")}");
            var options = new DbContextOptionsBuilder<OrderDbcontext>().UseSqlServer(config.GetConnectionString("DefaultConnection")).Options;
            return new OrderDbcontext(options);
        }
    }
}
