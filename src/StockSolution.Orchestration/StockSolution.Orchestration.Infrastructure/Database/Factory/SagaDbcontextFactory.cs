using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Infrastructure.Database.Factory
{
    public class SagaDbcontextFactory : IDesignTimeDbContextFactory<SagaDbcontext>
    {
        public SagaDbcontext CreateDbContext(string[] args)
        {
            var direct = Directory.GetCurrentDirectory();
            var fullpath = Path.GetFullPath("../StockSolution.Orchestration.Presentation/appsettings.json", direct);
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile(fullpath).AddUserSecrets("d868a8e3-6d9a-43f0-a104-92e85da9ede0").Build();
            var options = new DbContextOptionsBuilder<SagaDbcontext>().UseSqlServer(config.GetConnectionString("DefaultConnection"));
            return new SagaDbcontext(options.Options);
        }
    }
}
